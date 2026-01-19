using BookMetadataEnrichmentService.Models;

namespace BookMetadataEnrichmentService.Services
{
    public interface IMetadataService
    {
        Task<EnrichmentResponse> EnrichMetadataAsync(EnrichmentRequest request);
    }
}