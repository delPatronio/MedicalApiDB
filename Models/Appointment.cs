
namespace MedicalApi.Models;

public class Appointment
{
    public int Id { get; set; }

    public int PatientId { get; set; }

    public int DoctorId { get; set; }

    public DateTime AppointmentDate { get; set; }

    public string? Reason { get; set; }

    public string Status { get; set; } = "Scheduled";

    // Навигация к пациенту
    public Patient Patient { get; set; } = null!;

    // Навигация к врачу
    public Doctor Doctor { get; set; } = null!;
}
