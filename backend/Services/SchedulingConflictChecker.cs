using System.Linq.Expressions;
using backend.Data;
using backend.Entities;
using backend.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace backend.Services
{
    public class SchedulingConflictChecker
    {
        private readonly ApplicationDbContext _context;

        public SchedulingConflictChecker(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CheckForConflictsAsync(
            string doctorId,
            string patientId,
            DateTime startTime,
            int durationMinutes,
            Guid? excludeAppointmentId = null)
        {
            var endTime = startTime.AddMinutes(durationMinutes);

            if (await HasConflictAsync(doctorId, startTime, endTime, a => a.DoctorId == doctorId, excludeAppointmentId))
                throw new SchedulingConflictException("Doctor has a conflicting appointment");

            if (await HasConflictAsync(patientId, startTime, endTime, a => a.PatientId == patientId, excludeAppointmentId))
                throw new SchedulingConflictException("Patient has a conflicting appointment");
        }

        private async Task<bool> HasConflictAsync(
            string userId,
            DateTime newStart,
            DateTime newEnd,
            Expression<Func<Appointment, bool>> userPredicate,
            Guid? excludeAppointmentId)
        {
            return await _context.Appointments
                .Where(userPredicate)
                .Where(a => a.Id != excludeAppointmentId)
                .AnyAsync(a =>
                    a.AppointmentDateTime < newEnd &&
                    a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > newStart
                );
        }
    }
}