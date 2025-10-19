using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp3.Models
{
    public class Review : IValidatableObject
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        [Required, MaxLength(100)]
        public string ReviewerName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime ReviewDate { get; set; } = DateTime.UtcNow;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ReviewDate.Date > DateTime.UtcNow.Date)
                yield return new ValidationResult(
                    "Review date cannot be in the future.", 
                    new[] { nameof(ReviewDate) });

            if (string.IsNullOrWhiteSpace(ReviewerName))
                yield return new ValidationResult(
                    "Reviewer name is required.", 
                    new[] { nameof(ReviewerName) });
        }
    }
}