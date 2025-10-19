using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp3.Models
{
    public class Book : IValidatableObject
    {
        [Key] 
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        public DateTime PublishedDate { get; set; }

        [MaxLength(500)]
        public string Summary { get; set; } = string.Empty;

        // Required FK to Author
        [ForeignKey(nameof(Author))]
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        // Navigation properties
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();

        public IEnumerable<ValidationResult> Validate(ValidationContext _)
        {
            if (PublishedDate.Date > DateTime.UtcNow.Date)
                yield return new ValidationResult(
                    "Published date cannot be in the future.", 
                    new[] { nameof(PublishedDate) });
        }
    }
}