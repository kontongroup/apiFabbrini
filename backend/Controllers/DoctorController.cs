using backend.Data;
using backend.Enums;
using backend.Records;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DoctorsController> _logger;

        public DoctorsController(ApplicationDbContext context, ILogger<DoctorsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetDoctorsAsync()
        {
            try
            {
                var doctors = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.UserType == UserType.Doctor)
                    .OrderByDescending(u => u.Id)
                    .Select(u => new DoctorResponse(
                        u.Id,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.Specialty.Name ?? "",
                        u.LicenseNumber,
                        u.CreatedAt,
                        u.UpdatedAt
                    ))
                    .ToListAsync();

                return Ok(doctors);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving doctors: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorResponse>> GetDoctorAsync(string id)
        {
            try
            {
                var doctor = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Doctor);

                if (doctor == null)
                    return NotFound();

                var doctorResponse = new DoctorResponse(
                    doctor.Id,
                    doctor.FullName,
                    doctor.Email,
                    doctor.PhoneNumber,
                    doctor.Specialty?.Name ?? "",
                    doctor.LicenseNumber,
                    doctor.CreatedAt,
                    doctor.UpdatedAt
                );

                return Ok(doctorResponse);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving doctor by id, {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        // [HttpPost]
        // public async Task<ActionResult<DoctorResponse>> PostDoctorAsync(DoctorRegister doctor)
        // {
        //     try
        //     {
        //         if (!ModelState.IsValid)
        //         {
        //             var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        //             _logger.LogWarning("ModelState errors: " + string.Join(", ", errors));
        //             return BadRequest(ModelState);
        //         }

        //         var newDoctor = new AppUser
        //         {
        //             FullName = doctor.FullName,
        //             Email = doctor.Email,
        //             UserName = doctor.Email,
        //             LicenseNumber = doctor.LicenseNumber,
        //             SpecialtyId = doctor.SpecialtyId,
        //             UserType = UserType.Doctor,
        //         };

        //         await _context.Users.AddAsync(newDoctor);

        //         await _context.SaveChangesAsync();

        //         var doctorResponse = new DoctorResponse(
        //             newDoctor.Id,
        //             newDoctor.FullName,
        //             newDoctor.LicenseNumber,
        //             newDoctor.SpecialtyId,
        //             newDoctor.CreatedAt,
        //             newDoctor.UpdatedAt
        //         );

        //         return Ok(doctorResponse);
        //     }
        //     catch (Exception e)
        //     {
        //         _logger.LogError($"Error creating doctor: {e.Message} - {e.StackTrace}");
        //         return StatusCode(StatusCodes.Status500InternalServerError);
        //     }
        // }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDoctorAsync(string id, DoctorUpdate doctor)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                if (id != doctor.Id)
                    return BadRequest();

                var existingDoctor = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Doctor);

                if (existingDoctor == null)
                    return NotFound();

                existingDoctor.FullName = doctor.FullName;
                existingDoctor.LicenseNumber = doctor.LicenseNumber;
                existingDoctor.SpecialtyId = doctor.SpecialtyId;
                existingDoctor.Email = doctor.Email;
                existingDoctor.UserName = doctor.Email;
                existingDoctor.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException e)
            {
                if (!await DoctorExistsAsync(id))
                    return NotFound();

                _logger.LogError($"Error updating doctor {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error updating doctor: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctorAsync(string id)
        {
            try
            {
                var doctor = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Doctor);

                if (doctor == null)
                    return NotFound();

                _context.Users.Remove(doctor);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error deleting doctor {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private async Task<bool> DoctorExistsAsync(string id) => await _context.Users.AnyAsync(u => u.Id == id && u.UserType == UserType.Doctor);
    }
}
