using MedicalApi.Models;
using MedicalApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentRepository _repository;

    public AppointmentsController(IAppointmentRepository repository)
    {
        _repository = repository;
    }

    // GET: api/appointments
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var appointments = await _repository.GetAllAsync();

        return Ok(appointments);
    }

    // GET: api/appointments/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var appointment = await _repository.GetByIdAsync(id);

        if (appointment == null)
            return NotFound("Запись не найдена");

        return Ok(appointment);
    }

    // GET: api/appointments/patient/1
    [HttpGet("patient/{patientId:int}")]
    public async Task<IActionResult> GetByPatientId([FromRoute] int patientId)
    {
        var appointments =
            await _repository.GetByPatientIdAsync(patientId);

        return Ok(appointments);
    }

    // POST: api/appointments
    [HttpPost]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        var newAppointment = await _repository.AddAsync(appointment);

        if (newAppointment == null)
            return Conflict(
                "Пациент или врач не найдены, либо время уже занято");

        return CreatedAtAction(
            nameof(GetById),
            new { id = newAppointment.Id },
            newAppointment
        );
    }

    // PATCH: api/appointments/1/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id, [FromBody] string status)
    {
        string[] allowedStatuses =
        {
            "Scheduled",
            "Completed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(status))
            return BadRequest("Недопустимый статус записи");

        var updated = await _repository.UpdateStatusAsync(id, status);

        if (!updated)
            return NotFound("Запись не найдена");

        return Ok("Статус записи изменён");
    }

    // DELETE: api/appointments/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        if (!deleted)
            return NotFound("Запись не найдена");

        return NoContent();
    }
}
