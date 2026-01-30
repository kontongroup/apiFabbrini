using backend.DTOs;

namespace backend.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync();
        Task<AppointmentDto> GetAppointmentByIdAsync(Guid id);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(string doctorId);
        Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientAsync(string patientId);
        Task<AppointmentDto> CreateAppointmentAsync(AppointmentCreateDto appointmentDto);

        Task UpdateAppointmentAsync(
            Guid id,
            AppointmentUpdateDto appointmentDto
        );

        Task DeleteAppointmentAsync(Guid id);
    }
}