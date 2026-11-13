
using MedicalApi.Models;

namespace MedicalApi.Repositories;

public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync();

    Task<Appointment?> GetByIdAsync(int id);

    Task<List<Appointment>> GetByPatientIdAsync(int patientId);

    Task<Appointment?> AddAsync(Appointment appointment);

    Task<bool> UpdateStatusAsync(int id, string status);

    Task<bool> DeleteAsync(int id);
}
