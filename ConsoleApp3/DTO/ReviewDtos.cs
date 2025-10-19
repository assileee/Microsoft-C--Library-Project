using System.ComponentModel.DataAnnotations;

namespace ConsoleApp3.DTO
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = "";
        public string ReviewerName { get; set; } = "";
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime ReviewDate { get; set; }
    }

    public class CreateReviewDto
    {
        [Required]
        public int BookId { get; set; }
        
        [Required, MaxLength(100)]
        public string ReviewerName { get; set; } = "";
        
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }
        
        [MaxLength(1000)]
        public string? Comment { get; set; }
    }

    public class UpdateReviewDto : CreateReviewDto
    {
        public int Id { get; set; }
    }
}