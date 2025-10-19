namespace ConsoleApp3.DTO
{
    public class AuthorBriefDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    public class AuthorDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Biography { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<BookBriefDto> Books { get; set; } = new();
    }

    // NOT sealed so UpdateAuthorDto can inherit
    public class CreateAuthorDto
    {
        public string Name { get; set; } = "";
        public string? Biography { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public class UpdateAuthorDto : CreateAuthorDto
    {
        public int Id { get; set; }
    }

    public class BookBriefDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public DateTime PublishedDate { get; set; }
    }
}