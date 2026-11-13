using MedicalApi.DTO;
using MedicalApi.Models;
using MedicalApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpravkasController : ControllerBase
{
    private readonly ISpravkaRepository _spravkaRepository;
    private readonly ISpravkaTypeRepository _spravkaTypeRepository;
    private readonly IPatientRepository _patientRepository;

    public SpravkasController(
        ISpravkaRepository spravkaRepository,
        ISpravkaTypeRepository spravkaTypeRepository,
        IPatientRepository patientRepository)
    {
        _spravkaRepository = spravkaRepository;
        _spravkaTypeRepository = spravkaTypeRepository;
        _patientRepository = patientRepository;
    }

    // GET: api/spravkas
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var spravkas = await _spravkaRepository.GetAllAsync();

        return Ok(spravkas);
    }

    // GET: api/spravkas/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var spravka = await _spravkaRepository.GetByIdAsync(id);

        if (spravka == null)
            return NotFound("Справка не найдена");

        return Ok(spravka);
    }

    // GET: api/spravkas/patient/1
    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetByPatientId(int patientId)
    {
        var patient = await _patientRepository.GetByIdAsync(patientId);

        if (patient == null)
            return NotFound("Пациент не найден");

        var spravkas = await _spravkaRepository.GetByPatientIdAsync(patientId);

        return Ok(spravkas);
    }

    // POST: api/spravkas
    [HttpPost]
    public async Task<IActionResult> Create(CreateSpravkaDto dto)
    {
        // Проверяем существование пациента
        var patient = await _patientRepository.GetByIdAsync(dto.PatientId);

        if (patient == null)
            return NotFound("Пациент не найден");

        // Проверяем существование типа справки
        var type = await _spravkaTypeRepository.GetByIdAsync(dto.SpravkaTypeId);

        if (type == null)
            return NotFound("Тип справки не найден");

        // Создаём справку
        var spravka = new Spravka
        {
            PatientId = dto.PatientId,
            SpravkaTypeId = dto.SpravkaTypeId,
            Name = type.Name,
            Price = type.Price,
            IssuedAt = dto.IssuedAt
        };

        var created = await _spravkaRepository.AddAsync(spravka);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created
        );
    }

    // PUT: api/spravkas/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id, Spravka spravka)
    {
        if (id != spravka.Id)
            return BadRequest("ID не совпадают");

        var patient = await _patientRepository.GetByIdAsync(
            spravka.PatientId);

        if (patient == null)
            return NotFound("Пациент не найден");

        var type = await _spravkaTypeRepository.GetByIdAsync(
            spravka.SpravkaTypeId);

        if (type == null)
            return NotFound("Вид справки не найден");

        var updated = await _spravkaRepository.UpdateAsync(spravka);

        if (!updated)
            return NotFound("Справка не найдена");

        return Ok("Справка успешно обновлена");
    }

    // DELETE: api/spravkas/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _spravkaRepository.DeleteAsync(id);

        if (!deleted)
            return NotFound("Справка не найдена");

        return NoContent();
    }
}
