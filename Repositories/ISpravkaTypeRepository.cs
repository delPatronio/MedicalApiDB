
using MedicalApi.Models;

namespace MedicalApi.Repositories;

public interface ISpravkaTypeRepository
{
    Task<List<SpravkaType>> GetAllAsync();

    Task<SpravkaType?> GetByIdAsync(int id);

    Task<SpravkaType> AddAsync(SpravkaType type);

    Task<bool> UpdateAsync(SpravkaType type);

    Task<bool> DeleteAsync(int id);

    Task<bool> HasIssuedSpravkasAsync(int id);
}
