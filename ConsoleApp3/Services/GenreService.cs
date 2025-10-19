using ConsoleApp3.DTO;
using ConsoleApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp3.Services
{
    public interface IGenreService
    {
        Task<List<GenreDto>> GetAllAsync();
        Task<GenreDto?> GetByIdAsync(int id);
        Task<GenreDto> CreateAsync(CreateGenreDto dto);
        Task UpdateAsync(UpdateGenreDto dto);
        Task DeleteAsync(int id);
    }

    public sealed class GenreService : IGenreService
    {
        private readonly Library_AppContext _ctx;

        public GenreService(Library_AppContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<GenreDto>> GetAllAsync()
        {
            var data = await _ctx.Genres.AsNoTracking().ToListAsync();
            return data.Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            }).ToList();
        }

        public async Task<GenreDto?> GetByIdAsync(int id)
        {
            var g = await _ctx.Genres.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return g is null ? null : new GenreDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description
            };
        }

        public async Task<GenreDto> CreateAsync(CreateGenreDto dto)
        {
            var g = new Genre 
            { 
                Name = dto.Name, 
                Description = dto.Description 
            };
            
            _ctx.Genres.Add(g);
            await _ctx.SaveChangesAsync();
            
            return new GenreDto 
            { 
                Id = g.Id, 
                Name = g.Name, 
                Description = g.Description 
            };
        }

        public async Task UpdateAsync(UpdateGenreDto dto)
        {
            var g = await _ctx.Genres.FindAsync(dto.Id) 
                ?? throw new KeyNotFoundException("Genre not found.");
            
            g.Name = dto.Name;
            g.Description = dto.Description;
            
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var g = await _ctx.Genres.FindAsync(id) 
                ?? throw new KeyNotFoundException("Genre not found.");
            
            _ctx.Genres.Remove(g);
            await _ctx.SaveChangesAsync();
        }
    }
}