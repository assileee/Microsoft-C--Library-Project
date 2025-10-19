namespace ConsoleApp3.DTO
{
    public class GenreDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class CreateGenreDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class UpdateGenreDto : CreateGenreDto
    {
        public int Id { get; set; }
    }
}