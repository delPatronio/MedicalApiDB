namespace MedicalApi.DTO;

public class CreateSpravkaDto
{
    public int PatientId { get; set; }

    public int SpravkaTypeId { get; set; }

    public DateTime IssuedAt { get; set; }
}