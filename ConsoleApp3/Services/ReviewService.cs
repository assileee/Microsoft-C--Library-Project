using ConsoleApp3.DTO;
using ConsoleApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp3.Services
{
    public interface IReviewService
    {
        Task<List<ReviewDto>> GetAllAsync();
        Task<List<ReviewDto>> GetByBookIdAsync(int bookId);
        Task<ReviewDto?> GetByIdAsync(int id);
        Task<ReviewDto> CreateAsync(CreateReviewDto dto);
        Task UpdateAsync(UpdateReviewDto dto);
        Task DeleteAsync(int id);
    }

    public sealed class ReviewService : IReviewService
    {
        private readonly Library_AppContext _ctx;

        public ReviewService(Library_AppContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<ReviewDto>> GetAllAsync()
        {
            var data = await _ctx.Reviews
                .AsNoTracking()
                .Include(r => r.Book)
                .ToListAsync();
            
            return data.Select(r => new ReviewDto
            {
                Id = r.Id,
                BookId = r.BookId,
                BookTitle = r.Book.Title,
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = r.ReviewDate
            }).ToList();
        }

        public async Task<List<ReviewDto>> GetByBookIdAsync(int bookId)
        {
            var data = await _ctx.Reviews
                .AsNoTracking()
                .Include(r => r.Book)
                .Where(r => r.BookId == bookId)
                .ToListAsync();
            
            return data.Select(r => new ReviewDto
            {
                Id = r.Id,
                BookId = r.BookId,
                BookTitle = r.Book.Title,
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = r.ReviewDate
            }).ToList();
        }

        public async Task<ReviewDto?> GetByIdAsync(int id)
        {
            var r = await _ctx.Reviews
                .AsNoTracking()
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.Id == id);
            
            return r is null ? null : new ReviewDto
            {
                Id = r.Id,
                BookId = r.BookId,
                BookTitle = r.Book.Title,
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = r.ReviewDate
            };
        }

        public async Task<ReviewDto> CreateAsync(CreateReviewDto dto)
        {
            if (!await _ctx.Books.AnyAsync(b => b.Id == dto.BookId))
                throw new ArgumentException("BookId does not exist.");

            var r = new Review
            {
                BookId = dto.BookId,
                ReviewerName = dto.ReviewerName,
                Rating = dto.Rating,
                Comment = dto.Comment,
                ReviewDate = DateTime.UtcNow
            };
            
            _ctx.Reviews.Add(r);
            await _ctx.SaveChangesAsync();

            var book = await _ctx.Books.AsNoTracking().FirstAsync(b => b.Id == r.BookId);
            
            return new ReviewDto
            {
                Id = r.Id,
                BookId = r.BookId,
                BookTitle = book.Title,
                ReviewerName = r.ReviewerName,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = r.ReviewDate
            };
        }

        public async Task UpdateAsync(UpdateReviewDto dto)
        {
            var r = await _ctx.Reviews.FindAsync(dto.Id) 
                ?? throw new KeyNotFoundException("Review not found.");
            
            if (!await _ctx.Books.AnyAsync(b => b.Id == dto.BookId))
                throw new ArgumentException("BookId does not exist.");

            r.BookId = dto.BookId;
            r.ReviewerName = dto.ReviewerName;
            r.Rating = dto.Rating;
            r.Comment = dto.Comment;
            
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var r = await _ctx.Reviews.FindAsync(id) 
                ?? throw new KeyNotFoundException("Review not found.");
            
            _ctx.Reviews.Remove(r);
            await _ctx.SaveChangesAsync();
        }
    }
}