
using MedicalApi.Models;

namespace MedicalApi.Repositories;

public interface ISpravkaRepository
{
	Task<List<Spravka>> GetAllAsync();

	Task<Spravka?> GetByIdAsync(int id);

	Task<List<Spravka>> GetByPatientIdAsync(int patientId);

	Task<Spravka> AddAsync(Spravka spravka);

	Task<bool> UpdateAsync(Spravka spravka);

	Task<bool> DeleteAsync(int id);
}
