namespace MedicalApi.Models;

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string PolicyNumber { get; set; } = "";
    public bool HasAllergy { get; set; }
}
