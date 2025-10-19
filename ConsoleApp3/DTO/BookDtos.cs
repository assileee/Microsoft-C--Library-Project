namespace ConsoleApp3.DTO
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime PublishedDate { get; set; }
        public string Summary { get; set; } = "";
        public AuthorBriefDto Author { get; set; } = new();
    }

    public class CreateBookDto
    {
        public string Title { get; set; } = "";
        public DateTime PublishedDate { get; set; }
        public string Summary { get; set; } = "";
        public int AuthorId { get; set; }
    }

    public class UpdateBookDto : CreateBookDto
    {
        public int Id { get; set; }
    }
}