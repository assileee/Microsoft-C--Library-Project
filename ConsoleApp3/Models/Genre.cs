using System.ComponentModel.DataAnnotations;

namespace ConsoleApp3.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        // Navigation property for many-to-many relationship
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}