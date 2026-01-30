using backend.DTOs;
using backend.Exceptions;
using backend.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(
            IAppointmentService appointmentService,
            ILogger<AppointmentsController> logger)
        {
            _appointmentService = appointmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllAppointmentsAsync()
        {
            try
            {
                var appointments = await _appointmentService.GetAllAppointmentsAsync();

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");
                return BadRequest();
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointmentAsync(Guid id)
        {
            try
            {
                var appointment = await _appointmentService.GetAppointmentByIdAsync(id);

                if (appointment is null)
                    return NotFound();

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");
                return BadRequest();
            }
        }

        [HttpGet("doctor/{doctorId}")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointmentsByDoctorAsync(string doctorId)
        {
            try
            {
                var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId);

                if (appointments is null)
                    return NotFound();

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");
                return BadRequest();
            }
        }

        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointmentsByPatientAsync(string patientId)
        {
            try
            {
                var appointments = await _appointmentService.GetAppointmentsByPatientAsync(patientId);

                if (appointments is null)
                    return NotFound();

                return Ok(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> CreateAppointmentAsync(AppointmentCreateDto appointmentDto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();

                var appointment = await _appointmentService.CreateAppointmentAsync(appointmentDto);

                return Ok(appointment);
            }
            catch (SchedulingConflictException ex)
            {
                _logger.LogWarning(ex, "Scheduling conflict");

                return Conflict(new ProblemDetails
                {
                    Title = "Scheduling Conflict",
                    Detail = ex.Message,
                    Status = 409
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment");

                return BadRequest(new ProblemDetails
                {
                    Title = "Error creating appointment",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateAppointmentAsync(Guid id, AppointmentUpdateDto appointmentDto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest();

                await _appointmentService.UpdateAppointmentAsync(id, appointmentDto);

                return Ok();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (SchedulingConflictException ex)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Scheduling Conflict",
                    Detail = ex.Message,
                    Status = 409
                });
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");

                return BadRequest(new ProblemDetails
                {
                    Title = "Error updating appointment",
                    Detail = ex.Message,
                    Status = 400
                });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteAppointmentAsync(Guid id)
        {
            try
            {
                await _appointmentService.DeleteAppointmentAsync(id);

                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}; \n{ex.StackTrace}");
                return BadRequest();
            }
        }
    }
}