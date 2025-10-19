using ConsoleApp3.DTO;
using ConsoleApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp3.Services
{
    
    public interface IBookService
    {
        Task<List<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(int id);
        Task<BookDto> CreateAsync(CreateBookDto dto);
        Task UpdateAsync(UpdateBookDto dto);
        Task DeleteAsync(int id);
    }
    
    public sealed class BookService : IBookService
    {
        private readonly Library_AppContext _ctx;

        public BookService(Library_AppContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<BookDto>> GetAllAsync()
        {
            var data = await _ctx.Books.AsNoTracking().Include(b => b.Author).ToListAsync();
            return data.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedDate = b.PublishedDate,
                Summary = b.Summary,
                Author = new AuthorBriefDto { Id = b.Author.Id, Name = b.Author.Name }
            }).ToList();
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var b = await _ctx.Books.AsNoTracking().Include(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
            return b is null ? null : new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                PublishedDate = b.PublishedDate,
                Summary = b.Summary,
                Author = new AuthorBriefDto { Id = b.Author.Id, Name = b.Author.Name }
            };
        }

        public async Task<BookDto> CreateAsync(CreateBookDto dto)
        {
            if (dto.PublishedDate.Date > DateTime.UtcNow.Date)
                throw new ArgumentException("Published date cannot be in the future.");
    
            if (!await _ctx.Authors.AnyAsync(a => a.Id == dto.AuthorId))
                throw new ArgumentException("AuthorId does not exist.");

            var b = new Book 
            { 
                Title = dto.Title, 
                PublishedDate = dto.PublishedDate, 
                Summary = dto.Summary, 
                AuthorId = dto.AuthorId 
            };
    
            _ctx.Books.Add(b);
            await _ctx.SaveChangesAsync();

            var author = await _ctx.Authors.AsNoTracking().FirstAsync(a => a.Id == b.AuthorId);
            return new BookDto
            {
                Id = b.Id, 
                Title = b.Title, 
                PublishedDate = b.PublishedDate, 
                Summary = b.Summary,
                Author = new AuthorBriefDto { Id = author.Id, Name = author.Name }
            };
        }

        public async Task UpdateAsync(UpdateBookDto dto)
        {
            var b = await _ctx.Books.FindAsync(dto.Id) 
                    ?? throw new KeyNotFoundException("Book not found.");
    
            if (dto.PublishedDate.Date > DateTime.UtcNow.Date)
                throw new ArgumentException("Published date cannot be in the future.");
    
            if (!await _ctx.Authors.AnyAsync(a => a.Id == dto.AuthorId))
                throw new ArgumentException("AuthorId does not exist.");

            b.Title = dto.Title;
            b.PublishedDate = dto.PublishedDate;
            b.Summary = dto.Summary;
            b.AuthorId = dto.AuthorId;
    
            await _ctx.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var b = await _ctx.Books.FindAsync(id) 
                ?? throw new KeyNotFoundException("Book not found.");
            
            _ctx.Books.Remove(b);
            await _ctx.SaveChangesAsync();
        }
    }
}