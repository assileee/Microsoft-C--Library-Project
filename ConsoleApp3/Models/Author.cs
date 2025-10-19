using System.ComponentModel.DataAnnotations;

namespace ConsoleApp3.Models
{
    public class Author : IValidatableObject
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Biography { get; set; }

        public DateTime DateOfBirth { get; set; }

        // ⇩ one-to-many navigation
        public ICollection<Book> Books { get; set; } = new List<Book>();

        public IEnumerable<ValidationResult> Validate(ValidationContext _)
        {
            if (DateOfBirth.Date > DateTime.UtcNow.Date)
                yield return new ValidationResult("Date of birth cannot be in the future.", new[] { nameof(DateOfBirth) });
        }
    }
}