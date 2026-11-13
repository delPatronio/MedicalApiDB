using MedicalApi.Data;
using MedicalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalApi.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly ClinicDbContext _context;

    public PatientRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Получить всех пациентов
    public async Task<List<Patient>> GetAllAsync()
    {
        return await _context.Patients.ToListAsync();
    }

    // Получить пациента по ID
    public async Task<Patient?> GetByIdAsync(int id)
    {
        return await _context.Patients
            .Include(p => p.Spravkas)
            .ThenInclude(s => s.SpravkaType)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    // Добавить пациента
    public async Task<Patient> AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);

        await _context.SaveChangesAsync();

        return patient;
    }

    // Обновить данные пациента
    public async Task UpdateAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
    }

    // Удалить пациента
    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _context.Patients.FindAsync(id);

        if (patient == null)
            return false;

        _context.Patients.Remove(patient);

        await _context.SaveChangesAsync();

        return true;
    }
}
