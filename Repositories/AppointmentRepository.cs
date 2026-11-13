
using MedicalApi.Data;
using MedicalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalApi.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly ClinicDbContext _context;

    public AppointmentRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Получить все записи
    public async Task<List<Appointment>> GetAllAsync()
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }

    // Получить запись по ID
    public async Task<Appointment?> GetByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // Получить записи пациента
    public async Task<List<Appointment>> GetByPatientIdAsync(int patientId)
    {
        return await _context.Appointments
            .Include(a => a.Doctor)
            .Where(a => a.PatientId == patientId)
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }

    // Создать запись
    public async Task<Appointment?> AddAsync(Appointment appointment)
    {
        // Проверяем пациента
        bool patientExists = await _context.Patients
            .AnyAsync(p => p.Id == appointment.PatientId);

        if (!patientExists)
            return null;

        // Проверяем врача
        bool doctorExists = await _context.Doctors
            .AnyAsync(d => d.Id == appointment.DoctorId);

        if (!doctorExists)
            return null;

        // Проверяем, свободно ли время врача
        bool timeOccupied = await _context.Appointments
            .AnyAsync(a =>
                a.DoctorId == appointment.DoctorId &&
                a.AppointmentDate == appointment.AppointmentDate &&
                a.Status == "Scheduled");

        if (timeOccupied)
            return null;

        appointment.Status = "Scheduled";

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        return appointment;
    }

    // Изменить статус записи
    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
            return false;

        appointment.Status = status;

        await _context.SaveChangesAsync();

        return true;
    }

    // Удалить запись
    public async Task<bool> DeleteAsync(int id)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
            return false;

        _context.Appointments.Remove(appointment);

        await _context.SaveChangesAsync();

        return true;
    }
}
