
namespace MedicalApi.DTO;

public class UpdatePatientDto
{
    public string Name { get; set; } = "";
    public string Gender { get; set; } = "";
    public DateOnly BirthDate { get; set; }
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string PolicyNumber { get; set; } = "";
    public bool HasAllergy { get; set; }
}
