using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using ApolloSecondaryStudentPortal.Models;
using ApolloSecondaryStudentPortal.Models.ViewModels;

namespace ApolloSecondaryStudentPortal.Services
{
    public class StudentNoticesService(
        TableServiceClient tableService,
        BlobServiceClient blobService,
        IConfiguration config) : IStudentNoticesService
    {
        private const string TableName = "notices";
        private const string ContainerName = "notices";
        private const string PartitionKey = "Notice";

        // ------------------------------------------------------------------
        // Fetch all active, non-expired entities from Table Storage
        // ------------------------------------------------------------------
        private async Task<List<NoticeEntity>> GetAllEntitiesAsync()
        {
            var tableClient = tableService.GetTableClient(TableName);
            var results = new List<NoticeEntity>();

            await foreach (var entity in tableClient.QueryAsync<NoticeEntity>(
                filter: $"PartitionKey eq '{PartitionKey}'"))
            {
                // Only show active notices that haven't expired
                if (!entity.IsActive) continue;
                if (entity.ExpiryDate.HasValue && entity.ExpiryDate.Value < DateTime.UtcNow) continue;

                results.Add(entity);
            }

            return results;
        }

        // ------------------------------------------------------------------
        // Filter options
        // ------------------------------------------------------------------
        public async Task<NoticeFilterViewModel> GetFilterOptionsAsync()
        {
            var all = await GetAllEntitiesAsync();

            return new NoticeFilterViewModel
            {
                AvailableCategories = [.. all
                    .Where(n => !string.IsNullOrWhiteSpace(n.Category))
                    .Select(n => n.Category!)
                    .Distinct()
                    .OrderBy(c => c)]
            };
        }

        // ------------------------------------------------------------------
        // Filtered list
        // ------------------------------------------------------------------
        public async Task<List<NoticeViewModel>> GetFilteredAsync(
            string? category, string? importance, string? sort)
        {
            var all = await GetAllEntitiesAsync();
            var filtered = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(category))
                filtered = filtered.Where(n => n.Category == category);

            if (importance == "important")
                filtered = filtered.Where(n => n.IsImportant);
            else if (importance == "normal")
                filtered = filtered.Where(n => !n.IsImportant);

            filtered = sort == "oldest"
                ? filtered.OrderBy(n => n.PublishedDate)
                : filtered.OrderByDescending(n => n.PublishedDate); // default: latest first

            return [.. filtered.Select(n => new NoticeViewModel
            {
                RowKey        = n.RowKey,
                Title         = n.Title,
                Content       = n.Content,
                Category      = n.Category,
                IsImportant   = n.IsImportant,
                FileName      = n.FileName,
                PublishedDate = n.PublishedDate,
                ExpiryDate    = n.ExpiryDate
            })];
        }

        // ------------------------------------------------------------------
        // Single notice (for detail view)
        // ------------------------------------------------------------------
        public async Task<NoticeViewModel?> GetByRowKeyAsync(string rowKey)
        {
            var tableClient = tableService.GetTableClient(TableName);
            try
            {
                var response = await tableClient.GetEntityAsync<NoticeEntity>(PartitionKey, rowKey);
                var n = response.Value;
                return new NoticeViewModel
                {
                    RowKey = n.RowKey,
                    Title = n.Title,
                    Content = n.Content,
                    Category = n.Category,
                    IsImportant = n.IsImportant,
                    FileName = n.FileName,
                    PublishedDate = n.PublishedDate,
                    ExpiryDate = n.ExpiryDate
                };
            }
            catch
            {
                return null;
            }
        }

        // ------------------------------------------------------------------
        // Attachment download URL
        // ------------------------------------------------------------------
        public async Task<string?> GetAttachmentUrlAsync(string rowKey)
        {
            var tableClient = tableService.GetTableClient(TableName);

            NoticeEntity? entity;
            try
            {
                var response = await tableClient.GetEntityAsync<NoticeEntity>(PartitionKey, rowKey);
                entity = response.Value;
            }
            catch
            {
                return null;
            }

            if (entity == null || string.IsNullOrWhiteSpace(entity.FilePath))
                return null;

            // FilePath stored as full Azurite URL — return directly in dev
            var connectionString = config.GetConnectionString("AzureBlobStorage") ?? string.Empty;
            if (connectionString.Contains("UseDevelopmentStorage=true",
                    StringComparison.OrdinalIgnoreCase))
            {
                return entity.FilePath;
            }

            // Production — extract blob name and generate SAS token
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