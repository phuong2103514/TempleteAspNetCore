using Microsoft.EntityFrameworkCore;
using Pratice.DTO;
using Pratice.Exceptions;
using Pratice.Models;
using System.Text.Json;

namespace Pratice.Services
{
    public class AppointmentService
    {
        private readonly MyDbContext _context;

        public AppointmentService(MyDbContext context)
        {
            _context = context;
        }

        public async Task<bool> createAppointment(AppointmentRequest request)
        {
            var appointment = new Appointments
            {
                PatientName = request.PatientName,
                DoctorName = request.DoctorName,
                AppointmentDate = request.AppointmentDate,
                PhoneNumber = request.PhoneNumber,
                Status = request.Status,
                CreatedAt = DateTime.Now
            };

            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<AppointmentResponse>> getListAppointment()
        {
            return await _context.Appointments
                .Select(a => new AppointmentResponse
                {
                    Id = a.Id,
                    PatientName = a.PatientName,
                    DoctorName = a.DoctorName,
                    AppointmentDate = a.AppointmentDate,
                    PhoneNumber = a.PhoneNumber,
                    Status = a.Status,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<bool> updateAppointment(int id, AppointmentRequest request)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if(appointment == null)
            {
                throw new BadRequestException("Không tìm thấy lịch hẹn");
            }

            appointment.PatientName = request.PatientName;
            appointment.DoctorName = request.DoctorName;
            appointment.AppointmentDate = request.AppointmentDate;
            appointment.PhoneNumber = request.PhoneNumber;
            appointment.Status = request.Status;
            appointment.CreatedAt = request.CreatedAt;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> deleteAppointment(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if(appointment == null)
            {
                throw new BadRequestException("Không tìm thấy lịch hẹn");
            }

            _context.Appointments.Remove(appointment);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
