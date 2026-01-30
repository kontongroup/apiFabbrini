using backend.Classes;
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
    public class PatientsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PatientsController> _logger;

        public PatientsController(ApplicationDbContext context, ILogger<PatientsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientResponse>>> GetPatientsAsync()
        {
            try
            {
                var patients = await _context.Users
                    .AsNoTracking()
                    .Where(u => u.UserType == UserType.Patient)
                    .OrderByDescending(u => u.Id)
                    .Select(u => new PatientResponse(
                        u.Id,
                        u.FullName,
                        u.Email,
                        u.PhoneNumber,
                        u.BloodType,
                        u.Allergies,
                        u.MedicalHistory,
                        u.CreatedAt,
                        u.UpdatedAt))
                    .ToListAsync();

                return Ok(patients);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving patients: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PatientResponse>> GetPatientAsync(string id)
        {
            try
            {
                var patient = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Patient);

                if (patient == null)
                    return NotFound();

                var patientResponse = new PatientResponse(
                    patient.Id,
                    patient.FullName,
                    patient.Email,
                    patient.PhoneNumber,
                    patient.BloodType,
                    patient.Allergies,
                    patient.MedicalHistory,
                    patient.CreatedAt,
                    patient.UpdatedAt);

                return Ok(patientResponse);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving patient by id, {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        // [HttpPost]
        // public async Task<ActionResult<PatientResponse>> PostPatientAsync(PatientRegister patient)
        // {
        //     try
        //     {
        //         if (!ModelState.IsValid)
        //         {
        //             var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        //             _logger.LogWarning("ModelState errors: " + string.Join(", ", errors));
        //             return BadRequest(ModelState);
        //         }

        //         var newPatient = new AppUser
        //         {
        //             FullName = patient.FullName,
        //             Email = patient.Email,
        //             UserName = patient.Email,
        //             PhoneNumber = patient.PhoneNumber,
        //             BloodType = patient.BloodType,
        //             Allergies = patient.Allergies,
        //             MedicalHistory = patient.MedicalHistory,
        //             UserType = UserType.Patient,
        //         };

        //         await _context.Users.AddAsync(newPatient);

        //         await _context.SaveChangesAsync();

        //         var patientResponse = new PatientResponse(
        //             newPatient.Id,
        //             newPatient.FullName,
        //             newPatient.Email,
        //             newPatient.PhoneNumber,
        //             newPatient.BloodType,
        //             newPatient.Allergies,
        //             newPatient.MedicalHistory,
        //             newPatient.CreatedAt,
        //             newPatient.UpdatedAt);

        //         return Ok(patientResponse);
        //     }
        //     catch (Exception e)
        //     {
        //         _logger.LogError($"Error creating patient: {e.Message} - {e.StackTrace}");
        //         return StatusCode(StatusCodes.Status500InternalServerError);
        //     }
        // }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPatientAsync(string id, PatientUpdate patient)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                if (id != patient.Id)
                    return BadRequest();

                var existingPatient = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Patient);

                if (existingPatient == null)
                    return NotFound();

                existingPatient.FullName = patient.FullName;
                existingPatient.Email = patient.Email;
                existingPatient.UserName = patient.Email;
                existingPatient.PhoneNumber = patient.PhoneNumber;
                existingPatient.BloodType = patient.BloodType;
                existingPatient.Allergies = patient.Allergies;
                existingPatient.MedicalHistory = patient.MedicalHistory;
                existingPatient.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException e)
            {
                if (!await PatientExistsAsync(id))
                    return NotFound();

                _logger.LogError($"Error updating patient {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error updating patient: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientAsync(string id)
        {
            try
            {
                var patient = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.UserType == UserType.Patient);

                if (patient == null)
                    return NotFound();

                _context.Users.Remove(patient);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error deleting patient {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private async Task<bool> PatientExistsAsync(string id) => await _context.Users.AnyAsync(u => u.Id == id && u.UserType == UserType.Patient);
    }
}
