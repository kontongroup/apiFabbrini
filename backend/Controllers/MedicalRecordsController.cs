using backend.Data;
using backend.Entities;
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
    public class MedicalRecordsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MedicalRecordsController> _logger;

        public MedicalRecordsController(ApplicationDbContext context, ILogger<MedicalRecordsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicalRecordResponse>>> GetMedicalRecordsAsync()
        {
            try
            {
                var medicalRecords = await _context.MedicalRecords
                    .AsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .Select(s => new MedicalRecordResponse(
                        s.Id,
                        s.PatientId,
                        s.DoctorId,
                        s.Diagnosis,
                        s.Treatment,
                        s.Prescription,
                        s.Notes,
                        s.CreatedAt,
                        s.UpdatedAt)
                    )
                    .ToListAsync();

                return Ok(medicalRecords);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving medical records: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<MedicalRecordResponse>> GetMedicalRecordAsync(Guid id)
        {
            try
            {
                var medicalRecord = await _context.MedicalRecords
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (medicalRecord == null)
                    return NotFound();

                var medicalRecordResponse = new MedicalRecordResponse(
                    medicalRecord.Id,
                    medicalRecord.PatientId,
                    medicalRecord.DoctorId,
                    medicalRecord.Diagnosis,
                    medicalRecord.Treatment,
                    medicalRecord.Prescription,
                    medicalRecord.Notes,
                    medicalRecord.CreatedAt,
                    medicalRecord.UpdatedAt
                );

                return Ok(medicalRecordResponse);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error retrieving medical record by id, {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> PutMedicalRecordAsync(Guid id, MedicalRecordUpdate medicalRecord)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                if (id != medicalRecord.Id)
                    return BadRequest();

                var existingMedicalRecord = await _context.MedicalRecords
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (existingMedicalRecord == null)
                    return NotFound("Medical record not found.");

                var doctor = await _context.Users.FirstOrDefaultAsync(x => x.Id == medicalRecord.DoctorId);
                if (doctor == null || doctor.UserType != UserType.Doctor)
                    return NotFound("Doctor not found.");

                var patient = await _context.Users.FirstOrDefaultAsync(x => x.Id == medicalRecord.PatientId);
                if (patient == null || patient.UserType != UserType.Patient)
                    return NotFound("Patient not found.");

                existingMedicalRecord.UpdateMedicalRecord(
                    medicalRecord.PatientId,
                    medicalRecord.DoctorId,
                    medicalRecord.Diagnosis,
                    medicalRecord.Treatment,
                    medicalRecord.Prescription,
                    medicalRecord.Notes
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException e)
            {
                if (!await MedicalRecordExistsAsync(id))
                    return NotFound();

                _logger.LogError($"Error updating medical record {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception e)
            {
                _logger.LogError($"Error updating medical record: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<ActionResult<MedicalRecordResponse>> PostMedicalRecordAsync(MedicalRecordRegister medicalRecord)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();

                var doctor = await _context.Users.FirstOrDefaultAsync(x => x.Id == medicalRecord.DoctorId);
                if (doctor == null || doctor.UserType != UserType.Doctor)
                    return NotFound("Doctor not found.");

                var patient = await _context.Users.FirstOrDefaultAsync(x => x.Id == medicalRecord.PatientId);
                if (patient == null || patient.UserType != UserType.Patient)
                    return NotFound("Patient not found.");

                var newMedicalRecord = new MedicalRecord(
                    medicalRecord.PatientId,
                    medicalRecord.DoctorId,
                    medicalRecord.Diagnosis,
                    medicalRecord.Treatment,
                    medicalRecord.Prescription,
                    medicalRecord.Notes
                );

                await _context.MedicalRecords.AddAsync(newMedicalRecord);

                await _context.SaveChangesAsync();

                var response = new MedicalRecordResponse(
                    newMedicalRecord.Id,
                    newMedicalRecord.PatientId,
                    newMedicalRecord.DoctorId,
                    newMedicalRecord.Diagnosis,
                    newMedicalRecord.Treatment,
                    newMedicalRecord.Prescription,
                    newMedicalRecord.Notes,
                    newMedicalRecord.CreatedAt,
                    newMedicalRecord.UpdatedAt
                );

                return Created();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error creating medical record: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteMedicalRecordAsync(Guid id)
        {
            try
            {
                var medicalRecord = await _context.MedicalRecords
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (medicalRecord == null)
                    return NotFound();

                _context.MedicalRecords.Remove(medicalRecord);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception e)
            {
                _logger.LogError($"Error deleting medical record {id}: {e.Message} - {e.StackTrace}");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        private async Task<bool> MedicalRecordExistsAsync(Guid id) => await _context.MedicalRecords.AnyAsync(e => e.Id == id);
    }
}