using ConsoleApp3.DTO;
using ConsoleApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp3.Services
{
    public interface IAuthorService
    {
        Task<List<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(int id);
        Task<AuthorDto> CreateAsync(CreateAuthorDto dto);
        Task UpdateAsync(UpdateAuthorDto dto);
        Task DeleteAsync(int id);
    }
    
    public sealed class AuthorService : IAuthorService
    {
        private readonly Library_AppContext _ctx;

        public AuthorService(Library_AppContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<AuthorDto>> GetAllAsync()
        {
            var data = await _ctx.Authors.AsNoTracking().Include(a => a.Books).ToListAsync();
            return data.Select(a => new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Biography = a.Biography,
                DateOfBirth = a.DateOfBirth,
                Books = a.Books.Select(b => new BookBriefDto
                {
                    Id = b.Id, 
                    Title = b.Title, 
                    PublishedDate = b.PublishedDate
                }).ToList()
            }).ToList();
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var a = await _ctx.Authors.AsNoTracking().Include(x => x.Books).FirstOrDefaultAsync(x => x.Id == id);
            return a is null ? null : new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Biography = a.Biography,
                DateOfBirth = a.DateOfBirth,
                Books = a.Books.Select(b => new BookBriefDto 
                { 
                    Id = b.Id, 
                    Title = b.Title, 
                    PublishedDate = b.PublishedDate 
                }).ToList()
            };
        }

        public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
        {
            if (dto.DateOfBirth.Date > DateTime.UtcNow.Date)
                throw new ArgumentException("Date of birth cannot be in the future.");
    
            var a = new Author 
            { 
                Name = dto.Name, 
                Biography = dto.Biography, 
                DateOfBirth = dto.DateOfBirth 
            };
    
            _ctx.Authors.Add(a);
            await _ctx.SaveChangesAsync();
    
            return new AuthorDto 
            { 
                Id = a.Id, 
                Name = a.Name, 
                Biography = a.Biography, 
                DateOfBirth = a.DateOfBirth, 
                Books = new() 
            };
        }

        public async Task UpdateAsync(UpdateAuthorDto dto)
        {
            var a = await _ctx.Authors.FindAsync(dto.Id) 
                    ?? throw new KeyNotFoundException("Author not found.");
    
            if (dto.DateOfBirth.Date > DateTime.UtcNow.Date)
                throw new ArgumentException("Date of birth cannot be in the future.");
    
            a.Name = dto.Name;
            a.Biography = dto.Biography;
            a.DateOfBirth = dto.DateOfBirth;
    
            await _ctx.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var a = await _ctx.Authors.FindAsync(id) 
                ?? throw new KeyNotFoundException("Author not found.");
            
            _ctx.Authors.Remove(a);
            await _ctx.SaveChangesAsync();
        }
    }
}