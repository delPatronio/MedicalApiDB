
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MedicalApi.Data;
using MedicalApi.Models;
using MedicalApi.DTOs;
using MedicalApi.Services;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly ClinicDbContext _context;
    private readonly IPasswordHasher<Account> _passwordHasher;
    private readonly JwtService _jwtService;

    public AccountsController(
        ClinicDbContext context,
        IPasswordHasher<Account> passwordHasher,
        JwtService jwtService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    // Регистрация пациента
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) ||
            string.IsNullOrWhiteSpace(dto.Password))
        {
            return BadRequest("Логин и пароль обязательны");
        }

        if (dto.Password.Length < 8)
        {
            return BadRequest("Пароль должен содержать минимум 8 символов");
        }

        string normalizedLogin = dto.Login.Trim().ToUpperInvariant();

        bool loginExists = await _context.Accounts
            .AnyAsync(a => a.NormalizedLogin == normalizedLogin);

        if (loginExists)
        {
            return BadRequest("Такой логин уже существует");
        }

        if (dto.PatientId.HasValue)
        {
            bool patientExists = await _context.Patients
                .AnyAsync(p => p.Id == dto.PatientId.Value);

            if (!patientExists)
            {
                return BadRequest("Пациент не найден");
            }

            bool patientHasAccount = await _context.Accounts
                .AnyAsync(a => a.PatientId == dto.PatientId.Value);

            if (patientHasAccount)
            {
                return BadRequest("У пациента уже есть аккаунт");
            }
        }

        var account = new Account
        {
            Login = dto.Login.Trim(),
            NormalizedLogin = normalizedLogin,
            Role = "Patient",
            PatientId = dto.PatientId,
            IsActive = true
        };

        account.PasswordHash = _passwordHasher.HashPassword(
            account,
            dto.Password);

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Регистрация успешна",
            account.Id,
            account.Login,
            account.Role
        });
    }

    // Вход в систему
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        string normalizedLogin = dto.Login.Trim().ToUpperInvariant();

        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.NormalizedLogin == normalizedLogin);

        if (account == null)
        {
            return Unauthorized("Неверный логин или пароль");
        }

        if (!account.IsActive)
        {
            return Unauthorized("Аккаунт отключён");
        }

        if (account.LockedUntil.HasValue &&
            account.LockedUntil.Value > DateTime.UtcNow)
        {
            return Unauthorized("Аккаунт временно заблокирован");
        }

        var result = _passwordHasher.VerifyHashedPassword(
            account,
            account.PasswordHash,
            dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            account.FailedLogins++;

            if (account.FailedLogins >= 5)
            {
                account.LockedUntil = DateTime.UtcNow.AddMinutes(10);
                account.FailedLogins = 0;
            }

            await _context.SaveChangesAsync();

            return Unauthorized("Неверный логин или пароль");
        }

        account.FailedLogins = 0;
        account.LockedUntil = null;
        account.LastLoginAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        string token = _jwtService.GenerateToken(account);

        return Ok(new
        {
            message = "Вход выполнен успешно",
            token,
            account.Login,
            account.Role
        });
    }
}
