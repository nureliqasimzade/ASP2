namespace ASP2.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; } = String.Empty;
        public string? Author { get; set; } = String.Empty;
        public string? Category { get; set; } = String.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int PageCount { get; set; }
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; }
    }
}