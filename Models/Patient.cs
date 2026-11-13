namespace MedicalApi.Models;


public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string PolicyNumber { get; set; } = "";
    public bool HasAllergy { get; set; }

    // Все записи пациента к врачам
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();

    // Все справки пациента
    public ICollection<Spravka> Spravkas { get; set; }
        = new List<Spravka>();
}

