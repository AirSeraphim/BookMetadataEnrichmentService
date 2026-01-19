namespace BookMetadataEnrichmentService.Models
{
    public class BookMetadata
    {
        public string? Title { get; set; }
        public List<string>? Authors { get; set; }
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? Publisher { get; set; }
        public string? PublishedDate { get; set; }
        public int? PageCount { get; set; }
        public List<string>? Categories { get; set; }
        public double? AverageRating { get; set; }
    }
}