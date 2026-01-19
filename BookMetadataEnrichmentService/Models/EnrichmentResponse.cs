using System.Text.Json.Serialization;

namespace BookMetadataEnrichmentService.Models
{
    public class EnrichmentResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public BookMetadata? Data { get; set; }

        public EnrichmentResponse(bool success, string message, BookMetadata? data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }
}