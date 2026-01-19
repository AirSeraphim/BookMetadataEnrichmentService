namespace BookMetadataEnrichmentService.Models
{
    public class EnrichmentRequest
    {
        public string? Title { get; set; } // Название книги
        public string? Author { get; set; } // Автор книги
        public string? Isbn { get; set; }   // ISBN книги
    }
}