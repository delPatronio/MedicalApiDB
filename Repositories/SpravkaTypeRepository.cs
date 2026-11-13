
using MedicalApi.Data;
using MedicalApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalApi.Repositories;

public class SpravkaTypeRepository : ISpravkaTypeRepository
{
    private readonly ClinicDbContext _context;

    public SpravkaTypeRepository(ClinicDbContext context)
    {
        _context = context;
    }

    // Получить весь каталог
    public async Task<List<SpravkaType>> GetAllAsync()
    {
        return await _context.SpravkaTypes.ToListAsync();
    }

    // Получить вид справки по ID
    public async Task<SpravkaType?> GetByIdAsync(int id)
    {
        return await _context.SpravkaTypes
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    // Добавить новый вид справки
    public async Task<SpravkaType> AddAsync(SpravkaType type)
    {
        _context.SpravkaTypes.Add(type);

        await _context.SaveChangesAsync();

        return type;
    }

    // Изменить вид справки
    public async Task<bool> UpdateAsync(SpravkaType type)
    {
        var existing = await _context.SpravkaTypes
            .FirstOrDefaultAsync(t => t.Id == type.Id);

        if (existing == null)
            return false;

        existing.Name = type.Name;
        existing.Price = type.Price;
        existing.ValidDays = type.ValidDays;
        existing.NeedsDoctorExam = type.NeedsDoctorExam;
        existing.ForChildren = type.ForChildren;

        await _context.SaveChangesAsync();

        return true;
    }

    // Проверить, есть ли выданные справки данного типа
    public async Task<bool> HasIssuedSpravkasAsync(int id)
    {
        return await _context.Spravkas
            .AnyAsync(s => s.SpravkaTypeId == id);
    }

    // Удалить вид справки
    public async Task<bool> DeleteAsync(int id)
    {
        var type = await _context.SpravkaTypes
            .FirstOrDefaultAsync(t => t.Id == id);

        if (type == null)
            return false;

        if (await HasIssuedSpravkasAsync(id))
            return false;

        _context.SpravkaTypes.Remove(type);

        await _context.SaveChangesAsync();

        return true;
    }
}
