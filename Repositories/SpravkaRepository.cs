
using MedicalApi.Data;
using MedicalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalApi.Repositories;

public class SpravkaRepository : ISpravkaRepository
{
    private readonly ClinicDbContext _context;

    public SpravkaRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Получить все справки
    public async Task<List<Spravka>> GetAllAsync()
    {
        return await _context.Spravkas
            .Include(s => s.Patient)
            .Include(s => s.SpravkaType)
            .ToListAsync();
    }

    // Получить справку по ID
    public async Task<Spravka?> GetByIdAsync(int id)
    {
        return await _context.Spravkas
            .Include(s => s.Patient)
            .Include(s => s.SpravkaType)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // Получить все справки конкретного пациента
    public async Task<List<Spravka>> GetByPatientIdAsync(int patientId)
    {
        return await _context.Spravkas
            .Include(s => s.SpravkaType)
            .Where(s => s.PatientId == patientId)
            .ToListAsync();
    }

    // Добавить справку
    public async Task<Spravka> AddAsync(Spravka spravka)
    {
        // Получаем тип справки из каталога
        var type = await _context.SpravkaTypes
            .FirstAsync(t => t.Id == spravka.SpravkaTypeId);

        // Название и цена берутся из каталога
        spravka.Name = type.Name;
        spravka.Price = type.Price;

        _context.Spravkas.Add(spravka);

        await _context.SaveChangesAsync();

        return spravka;
    }

    // Изменить справку
    public async Task<bool> UpdateAsync(Spravka spravka)
    {
        var existing = await _context.Spravkas
            .FirstOrDefaultAsync(s => s.Id == spravka.Id);

        if (existing == null)
            return false;

        var type = await _context.SpravkaTypes
            .FirstOrDefaultAsync(t => t.Id == spravka.SpravkaTypeId);

        if (type == null)
            return false;

        existing.PatientId = spravka.PatientId;
        existing.SpravkaTypeId = spravka.SpravkaTypeId;
        existing.Name = type.Name;
        existing.Price = type.Price;
        existing.IssuedAt = spravka.IssuedAt;

        await _context.SaveChangesAsync();

        return true;
    }

    // Удалить справку
    public async Task<bool> DeleteAsync(int id)
    {
        var spravka = await _context.Spravkas
            .FirstOrDefaultAsync(s => s.Id == id);

        if (spravka == null)
            return false;

        _context.Spravkas.Remove(spravka);

        await _context.SaveChangesAsync();

        return true;
    }
}
