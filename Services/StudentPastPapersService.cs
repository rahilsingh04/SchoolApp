using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using ApolloSecondaryStudentPortal.Models;
using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public class StudentPastPapersService(
        TableServiceClient tableService,
        BlobServiceClient blobService,
        IConfiguration config) : IStudentPastPapersService
    {
        private const string TableName = "pastpapers";
        private const string ContainerName = "pastpapers";
        private const string PartitionKey = "PastPaper";

        private async Task<List<PastPaperEntity>> GetAllEntitiesAsync()
        {
            var tableClient = tableService.GetTableClient(TableName);
            var results = new List<PastPaperEntity>();

            await foreach (var entity in tableClient.QueryAsync<PastPaperEntity>(
                filter: $"PartitionKey eq '{PartitionKey}'"))
            {
                results.Add(entity);
            }

            return results;
        }

        public async Task<PastPaperFilterViewModel> GetFilterOptionsAsync()
        {
            var all = await GetAllEntitiesAsync();

            return new PastPaperFilterViewModel
            {
                AvailableGrades = [.. all.Select(p => p.Grade).Distinct().OrderBy(g => g)],
                AvailableSubjects = [.. all.Select(p => p.Subject).Distinct().OrderBy(s => s)],
                AvailableYears = [.. all.Select(p => p.Year).Distinct().OrderByDescending(y => y)]
            };
        }

        public async Task<List<PastPaperViewModel>> GetFilteredAsync(
            string? grade, string? subject, int? year)
        {
            var all = await GetAllEntitiesAsync();
            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(grade))
                filtered = filtered.Where(p => p.Grade == grade);

            if (!string.IsNullOrWhiteSpace(subject))
                filtered = filtered.Where(p => p.Subject == subject);

            if (year.HasValue)
                filtered = filtered.Where(p => p.Year == year.Value);

            return [.. filtered
                .OrderByDescending(p => p.Year)
                .ThenBy(p => p.Subject)
                .ThenBy(p => p.Name)
                .Select(p => new PastPaperViewModel
                {
                    RowKey       = p.RowKey,
                    Name         = p.Name,
                    Subject      = p.Subject,
                    Grade        = p.Grade,
                    Year         = p.Year,
                    Description  = p.Description,
                    FileName     = p.FileName,
                    UploadedDate = p.UploadedDate
                })];
        }

        public async Task<string?> GetDownloadUrlAsync(string rowKey)
        {
            var tableClient = tableService.GetTableClient(TableName);

            PastPaperEntity? entity;
            try
            {
                var response = await tableClient.GetEntityAsync<PastPaperEntity>(
                    PartitionKey, rowKey);
                entity = response.Value;
            }
            catch
            {
                return null;
            }

            if (entity == null || string.IsNullOrWhiteSpace(entity.FilePath))
                return null;

            // FilePath is stored as a full Azurite URL, e.g.:
            // http://127.0.0.1:10000/devstoreaccount1/pastpapers/filename.pdf
            // We just redirect directly to it in development — no need to rebuild the URL.
            var connectionString = config.GetConnectionString("AzureBlobStorage") ?? string.Empty;
            if (connectionString.Contains("UseDevelopmentStorage=true",
                    StringComparison.OrdinalIgnoreCase))
            {
                // Return the stored URL directly — Azurite serves it as-is
                return entity.FilePath;
            }

            // Production — extract blob name from the stored URL and generate a SAS token
            var uri = new Uri(entity.FilePath);

            // URI path is /devstoreaccount1/pastpapers/filename.pdf
            // Last segment is the blob name
            var blobName = Uri.UnescapeDataString(uri.Segments.Last());

            var containerClient = blobService.GetBlobContainerClient(ContainerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync())
                return null;

            if (!blobClient.CanGenerateSasUri)
                return null;

            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = ContainerName,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(15)
            };
            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            return blobClient.GenerateSasUri(sasBuilder).ToString();
        }
    }
}