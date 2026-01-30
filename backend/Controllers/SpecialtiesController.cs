using backend.Data;
using backend.Entities;
using backend.Records;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class SpecialtiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SpecialtiesController> _logger;

        public SpecialtiesController(ApplicationDbContext context, ILogger<SpecialtiesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialtyResponse>>> GetSpecialtiesAsync()
        {
            try
            {
                var specialties = await _context.Specialties
                    .AsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .Select(s => new SpecialtyResponse(
                        s.Id,
                        s.Name,
                        s.Description,
                        s.CreatedAt,
                        s.UpdatedAt)
                    )
                    .ToListAsync();

                return Ok(specialties);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving specialties: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<SpecialtyResponse>> GetSpecialtyAsync(Guid id)
        {
            try
            {
                var specialty = await _context.Specialties
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (specialty == null)
                    return NotFound();

                var specialtyResponse = new SpecialtyResponse(
                    specialty.Id,
                    specialty.Name,
                    specialty.Description,
                    specialty.CreatedAt,
                    specialty.UpdatedAt
                );

                return Ok(specialty);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving specialty by id, {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> PutSpecialtyAsync(Guid id, SpecialtyUpdate specialty)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();

                if (id != specialty.Id)
                    return BadRequest();

                var existingSpecialty = await _context.Specialties
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (existingSpecialty == null)
                    return NotFound();

                existingSpecialty.Update(
                    specialty.Name,
                    specialty?.Description
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException e)
            {
                if (!await SpecialtyExistsAsync(id))
                    return NotFound();

                _logger.LogError($"Error updating specialty {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error updating specialty: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<ActionResult<SpecialtyResponse>> PostSpecialtyAsync(SpecialtyRegister specialty)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();

                var newSpecialty = new Specialty(
                    specialty.Name,
                    specialty.Description
                );

                await _context.Specialties.AddAsync(newSpecialty);

                await _context.SaveChangesAsync();

                return Created();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error creating specialty: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteSpecialtyAsync(Guid id)
        {
            try
            {
                var specialty = await _context.Specialties.FindAsync(id);

                if (specialty == null)
                    return NotFound();

                _context.Specialties.Remove(specialty);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error deleting specialty {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private async Task<bool> SpecialtyExistsAsync(Guid id) => await _context.Specialties.AnyAsync(e => e.Id == id);
    }
}
