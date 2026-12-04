
namespace MedicalApi.Models;

public class Account
{
    public int Id { get; set; }

    public string Login { get; set; } = "";

    // Нормализованный логин для проверки уникальности
    public string NormalizedLogin { get; set; } = "";

    // Здесь хранится хеш, а не настоящий пароль
    public string PasswordHash { get; set; } = "";

    // Patient, Doctor, Registrar или ChiefDoctor
    public string Role { get; set; } = "Patient";

    // Связь с карточкой пациента
    public int? PatientId { get; set; }

    public Patient? Patient { get; set; }

    // Связь с карточкой врача
    public int? DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    // Защита от подбора пароля
    public int FailedLogins { get; set; }

    public DateTime? LockedUntil { get; set; }

    // Данные для двухфакторной аутентификации
    public string? TwoFactorSecret { get; set; }

    public string? PendingTwoFactorSecret { get; set; }

    public bool IsTwoFactorEnabled { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    public string? LastLoginIp { get; set; }
}
