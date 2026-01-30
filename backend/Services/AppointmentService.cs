using backend.Data;
using backend.DTOs;
using backend.Entities;
using backend.Enums;
using backend.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly SchedulingConflictChecker _conflictChecker;

        public AppointmentService(
            ApplicationDbContext context,
            SchedulingConflictChecker conflictChecker)
        {
            _context = context;
            _conflictChecker = conflictChecker;
        }

        public async Task<IEnumerable<AppointmentDto>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .Select(a => new AppointmentDto(
                    a.Id,
                    a.Title,
                    a.AppointmentDateTime,
                    a.DurationMinutes,
                    a.Status,
                    a.Reason,
                    a.Notes,
                    a.DoctorId,
                    a.PatientId,
                    a.CreatedAt,
                    a.UpdatedAt,
                    a.Doctor.FullName,
                    a.Patient.FullName
                ))
                .ToListAsync();
        }

        public async Task<AppointmentDto> GetAppointmentByIdAsync(Guid id)
        {
            var appointment = await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                throw new KeyNotFoundException("Appointment not found");

            return new AppointmentDto(
                appointment.Id,
                appointment.Title,
                appointment.AppointmentDateTime,
                appointment.DurationMinutes,
                appointment.Status,
                appointment.Reason,
                appointment.Notes,
                appointment.DoctorId,
                appointment.PatientId,
                appointment.CreatedAt,
                appointment.UpdatedAt,
                appointment.Doctor.FullName,
                appointment.Patient.FullName
            );
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByDoctorAsync(string doctorId)
        {
            var doctor = await _context.Users.FirstOrDefaultAsync(u => u.Id == doctorId && u.UserType == UserType.Doctor);
            if (doctor == null)
                throw new KeyNotFoundException("Doctor not found");

            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.DoctorId == doctorId)
                .Include(a => a.Patient)
                .Select(a => new AppointmentDto(
                    a.Id,
                    a.Title,
                    a.AppointmentDateTime,
                    a.DurationMinutes,
                    a.Status,
                    a.Reason,
                    a.Notes,
                    a.DoctorId,
                    a.PatientId,
                    a.CreatedAt,
                    a.UpdatedAt,
                    a.Doctor.FullName,
                    a.Patient.FullName
                ))
                .ToListAsync();
        }

        public async Task<IEnumerable<AppointmentDto>> GetAppointmentsByPatientAsync(string patientId)
        {
            var patient = await _context.Users.FirstOrDefaultAsync(u => u.Id == patientId && u.UserType == UserType.Patient);
            if (patient == null)
                throw new KeyNotFoundException("Patient not found");

            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.PatientId == patientId)
                .Include(a => a.Doctor)
                .Select(a => new AppointmentDto(
                    a.Id,
                    a.Title,
                    a.AppointmentDateTime,
                    a.DurationMinutes,
                    a.Status,
                    a.Reason,
                    a.Notes,
                    a.DoctorId,
                    a.PatientId,
                    a.CreatedAt,
                    a.UpdatedAt,
                    a.Doctor.FullName,
                    a.Patient.FullName
                ))
                .ToListAsync();
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(AppointmentCreateDto appointmentDto)
        {
            await VerifyDoctorAndPatient(appointmentDto.DoctorId, appointmentDto.PatientId);

            await _conflictChecker.CheckForConflictsAsync(
                appointmentDto.DoctorId,
                appointmentDto.PatientId,
                appointmentDto.AppointmentDateTime,
                appointmentDto.DurationMinutes);

            var appointment = new Appointment(
                appointmentDto.Title,
                appointmentDto.AppointmentDateTime,
                appointmentDto.DurationMinutes,
                AppointmentStatus.Scheduled,
                appointmentDto.Reason,
                appointmentDto.Notes,
                appointmentDto.DoctorId,
                appointmentDto.PatientId);

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            return await GetAppointmentByIdAsync(appointment.Id);
        }

        public async Task UpdateAppointmentAsync(Guid id, AppointmentUpdateDto appointmentDto)
        {
            var appointment = await _context.Appointments.FindAsync(id)
                ?? throw new KeyNotFoundException("Appointment not found");

            if (appointmentDto.AppointmentDateTime.HasValue || appointmentDto.DurationMinutes.HasValue)
            {
                await _conflictChecker.CheckForConflictsAsync(
                    appointment.DoctorId,
                    appointment.PatientId,
                    appointmentDto.AppointmentDateTime ?? appointment.AppointmentDateTime,
                    appointmentDto.DurationMinutes ?? appointment.DurationMinutes,
                    id);
            }

            appointment.UpdateAppointment(
                appointmentDto.Title ?? appointment.Title,
                appointmentDto.AppointmentDateTime ?? appointment.AppointmentDateTime,
                appointmentDto.DurationMinutes ?? appointment.DurationMinutes,
                appointmentDto.Status ?? appointment.Status,
                appointmentDto.Reason ?? appointment.Reason,
                appointmentDto.Notes ?? appointment.Notes,
                appointment.DoctorId,
                appointment.PatientId);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAppointmentAsync(Guid id)
        {
            var appointment = await _context.Appointments.FindAsync(id)
                ?? throw new KeyNotFoundException("Appointment not found");

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }

        private async Task VerifyDoctorAndPatient(string doctorId, string patientId)
        {
            var doctor = await _context.Users.FirstOrDefaultAsync(u => u.Id == doctorId && u.UserType == UserType.Doctor);
            if (doctor == null)
                throw new ArgumentException("Invalid doctor ID");

            var patient = await _context.Users.FirstOrDefaultAsync(u => u.Id == patientId && u.UserType == UserType.Patient);
            if (patient == null)
                throw new ArgumentException("Invalid patient ID");
        }
    }
}