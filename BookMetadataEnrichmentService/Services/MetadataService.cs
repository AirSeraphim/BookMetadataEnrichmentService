using BookMetadataEnrichmentService.Models;
using Newtonsoft.Json;
using System.Text;

namespace BookMetadataEnrichmentService.Services
{
    public class MetadataService : IMetadataService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<MetadataService> _logger;

        public MetadataService(IHttpClientFactory httpClientFactory, ILogger<MetadataService> logger)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<EnrichmentResponse> EnrichMetadataAsync(EnrichmentRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Title) && string.IsNullOrEmpty(request.Author) && string.IsNullOrEmpty(request.Isbn))
                {
                    return new EnrichmentResponse(false, "Title, Author, or ISBN must be provided.");
                }

                var client = _httpClientFactory.CreateClient("GoogleBooksClient");

                // Формируем строку поиска для Google Books API
                StringBuilder queryBuilder = new StringBuilder();
                if (!string.IsNullOrEmpty(request.Isbn))
                {
                    queryBuilder.Append($"isbn:{request.Isbn}");
                }
                else
                {
                    if (!string.IsNullOrEmpty(request.Title)) queryBuilder.Append($"intitle:{request.Title} ");
                    if (!string.IsNullOrEmpty(request.Author)) queryBuilder.Append($"inauthor:{request.Author} ");
                }

                var queryString = queryBuilder.ToString().TrimEnd();
                var requestUri = $"?q={Uri.EscapeDataString(queryString)}";

                var response = await client.GetAsync(requestUri);

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var externalBookInfo = JsonConvert.DeserializeObject<ExternalBookInfo>(jsonContent);

                    if (externalBookInfo?.Items != null && externalBookInfo.Items.Count > 0)
                    {
                        // Берём первый результат
                        var firstResult = externalBookInfo.Items[0];
                        var volumeInfo = firstResult.VolumeInfo;

                        if (volumeInfo != null)
                        {
                            var metadata = new BookMetadata
                            {
                                Title = volumeInfo.Title,
                                Authors = volumeInfo.Authors,
                                Description = volumeInfo.Description,
                                CoverImageUrl = volumeInfo.ImageLinks?.Thumbnail,
                                Publisher = volumeInfo.Publisher,
                                PublishedDate = volumeInfo.PublishedDate,
                                PageCount = volumeInfo.PageCount,
                                Categories = volumeInfo.Categories,
                                AverageRating = volumeInfo.AverageRating
                            };

                            return new EnrichmentResponse(true, "Metadata found.", metadata);
                        }
                        else
                        {
                            // Даже если volumeInfo == null, мы всё равно можем вернуть Success = true, но с пустыми данными
                            return new EnrichmentResponse(true, "Book found, but no detailed metadata available.", null);
                        }
                    }
                    else
                    {
                        return new EnrichmentResponse(false, "No books found matching the criteria.");
                    }
                }
                else
                {
                    _logger.LogError("External API request failed with status code: {StatusCode}", response.StatusCode);
                    return new EnrichmentResponse(false, $"External API request failed: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while enriching metadata.");
                return new EnrichmentResponse(false, $"Internal error: {ex.Message}");
            }
        }
    }
}