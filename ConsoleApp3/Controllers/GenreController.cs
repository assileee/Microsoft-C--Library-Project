using Microsoft.AspNetCore.Mvc;
using ConsoleApp3.DTO;
using ConsoleApp3.Services;

namespace ConsoleApp3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenreController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenreController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDto>>> Get()
        {
            var genres = await _genreService.GetAllAsync();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDto>> Get(int id)
        {
            var genre = await _genreService.GetByIdAsync(id);
            return genre is not null ? Ok(genre) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult<GenreDto>> Post(CreateGenreDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var created = await _genreService.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateGenreDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                await _genreService.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _genreService.DeleteAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}