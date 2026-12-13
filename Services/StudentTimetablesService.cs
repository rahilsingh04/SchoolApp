using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using ApolloSecondaryStudentPortal.Models;
using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public class StudentTimetablesService(
        TableServiceClient tableService,
        BlobServiceClient blobService,
        IConfiguration config) : IStudentTimetablesService
    {
        private const string TableName = "timetables";
        private const string ContainerName = "timetables";
        private const string PartitionKey = "Timetable";

        private async Task<List<TimetableEntity>> GetAllEntitiesAsync()
        {
            var tableClient = tableService.GetTableClient(TableName);
            var results = new List<TimetableEntity>();

            await foreach (var entity in tableClient.QueryAsync<TimetableEntity>(
                filter: $"PartitionKey eq '{PartitionKey}'"))
            {
                results.Add(entity);
            }

            return results;
        }

        public async Task<TimetableFilterViewModel> GetFilterOptionsAsync()
        {
            var all = await GetAllEntitiesAsync();

            return new TimetableFilterViewModel
            {
                AvailableGrades = [.. all.Select(t => t.Grade).Distinct().OrderBy(g => g)],
                AvailableYears = [.. all.Select(t => t.Year).Distinct().OrderByDescending(y => y)],
                AvailableTerms = [.. all.Select(t => t.Term).Distinct().OrderBy(t => t)]
            };
        }

        public async Task<List<TimetableViewModel>> GetFilteredAsync(string? grade, int? year, string? term)
        {
            var all = await GetAllEntitiesAsync();
            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(grade))
                filtered = filtered.Where(t => t.Grade == grade);

            if (year.HasValue)
                filtered = filtered.Where(t => t.Year == year.Value);

            if (!string.IsNullOrWhiteSpace(term))
                filtered = filtered.Where(t => t.Term == term);

            return [.. filtered
                .OrderByDescending(t => t.Year)
                .ThenBy(t => t.Grade)
                .ThenBy(t => t.Term)
                .Select(t => new TimetableViewModel
                {
                    RowKey       = t.RowKey,
                    Grade        = t.Grade,
                    Year         = t.Year,
                    Term         = t.Term,
                    Description  = t.Description,
                    FileName     = t.FileName,
                    UploadedDate = t.UploadedDate
                })];
        }

        public async Task<string?> GetDownloadUrlAsync(string rowKey)
        {
            var tableClient = tableService.GetTableClient(TableName);

            TimetableEntity? entity;
            try
            {
                var response = await tableClient.GetEntityAsync<TimetableEntity>(PartitionKey, rowKey);
                entity = response.Value;
            }
            catch
            {
                return null;
            }

            if (entity == null || string.IsNullOrWhiteSpace(entity.FilePath))
                return null;

            var connectionString = config.GetConnectionString("AzureBlobStorage") ?? string.Empty;
            if (connectionString.Contains("UseDevelopmentStorage=true",
                    StringComparison.OrdinalIgnoreCase))
            {
                return entity.FilePath;
            }

            var uri = new Uri(entity.FilePath);
            var blobName = Uri.UnescapeDataString(uri.Segments.Last());

            var containerClient = blobService.GetBlobContainerClient(ContainerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync()) return null;
            if (!blobClient.CanGenerateSasUri) return null;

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