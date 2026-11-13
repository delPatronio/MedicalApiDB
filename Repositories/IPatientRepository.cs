using MedicalApi.Models;

namespace MedicalApi.Repositories;

public interface IPatientRepository
{
    Task<List<Patient>> GetAllAsync();

    Task<Patient?> GetByIdAsync(int id);

    Task<Patient> AddAsync(Patient patient);

    Task UpdateAsync(Patient patient);

    Task<bool> DeleteAsync(int id);
}
