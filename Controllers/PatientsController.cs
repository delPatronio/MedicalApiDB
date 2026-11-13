using MedicalApi.DTO;
using MedicalApi.Models;
using MedicalApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly IPatientRepository _patientRepository;

    public PatientsController(IPatientRepository patientRepository)
    {
        _patientRepository = patientRepository;
    }

    // GET: api/patients
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _patientRepository.GetAllAsync();

        return Ok(patients);
    }

    // GET: api/patients/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);

        if (patient == null)
            return NotFound();

        return Ok(patient);
    }

    // POST: api/patients
    [HttpPost]
    public async Task<IActionResult> Create(CreatePatientDto dto)
    {
        // Проверяем, не существует ли уже пациент с таким номером полиса
        var patients = await _patientRepository.GetAllAsync();

        if (patients.Any(p => p.PolicyNumber == dto.PolicyNumber))
            return Conflict("Пациент с таким номером полиса уже существует");

        // Создаём нового пациента
        var patient = new Patient
        {
            Name = dto.Name,
            Gender = dto.Gender,
            BirthDate = dto.BirthDate,
            Phone = dto.Phone,
            Address = dto.Address,
            PolicyNumber = dto.PolicyNumber,
            HasAllergy = dto.HasAllergy
        };

        var created = await _patientRepository.AddAsync(patient);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created
        );
    }

    // PUT: api/patients/1

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto)
    {
        // Ищем пациента по ID
        var patient = await _patientRepository.GetByIdAsync(id);

        // Если пациент не найден
        if (patient == null)
        {
            return NotFound("Пациент не найден");
        }

        // Обновляем данные пациента
        patient.Name = dto.Name;
        patient.Gender = dto.Gender;
        patient.BirthDate = dto.BirthDate;
        patient.Phone = dto.Phone;
        patient.Address = dto.Address;
        patient.PolicyNumber = dto.PolicyNumber;
        patient.HasAllergy = dto.HasAllergy;

        // Сохраняем изменения
        await _patientRepository.UpdateAsync(patient);

        return Ok(patient);
    }


    // DELETE: api/patients/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _patientRepository.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}

