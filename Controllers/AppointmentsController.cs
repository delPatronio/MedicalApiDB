using MedicalApi.Models;
using Microsoft.AspNetCore.Mvc;

// Свой модуль: запись на приём к врачу
[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    public static List<Appointment> Appointments = new List<Appointment>
    {
        new Appointment { Id = 1, PatientId = 1, DoctorName = "Терапевт", Time = new DateTime(2026, 12, 1, 10, 0, 0), Reason = "Профосмотр" },
    };

    private static int _nextId = 2;

    // GET /api/appointments?patientId=1
    [HttpGet]
    public List<Appointment> GetAll(int? patientId)
    {
        if (patientId == null)
        {
            return Appointments;
        }
        return Appointments.Where(a => a.PatientId == patientId).ToList();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Appointment), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Appointment> GetById([FromRoute] int id)
    {
        Appointment? appointment = Appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null)
        {
            return NotFound();
        }
        return Ok(appointment);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Appointment), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Appointment> Create(Appointment appointment)
    {
        string? error = Validate(appointment, null);
        if (error != null)
        {
            return BadRequest(error);
        }

        appointment.Id = _nextId++;
        Appointments.Add(appointment);
        return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, appointment);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Appointment), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Appointment> Update([FromRoute] int id, Appointment appointment)
    {
        Appointment? existing = Appointments.FirstOrDefault(a => a.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        string? error = Validate(appointment, id);
        if (error != null)
        {
            return BadRequest(error);
        }

        existing.PatientId = appointment.PatientId;
        existing.DoctorName = appointment.DoctorName;
        existing.Time = appointment.Time;
        existing.Reason = appointment.Reason;
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete([FromRoute] int id)
    {
        Appointment? appointment = Appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null)
        {
            return NotFound();
        }

        Appointments.Remove(appointment);
        return NoContent();
    }

    private static string? Validate(Appointment appointment, int? ignoreId)
    {
        if (!PatientsController.Patients.Any(p => p.Id == appointment.PatientId))
        {
            return "Пациент с таким patientId не найден";
        }
        if (string.IsNullOrWhiteSpace(appointment.DoctorName))
        {
            return "Укажите врача";
        }
        if (string.IsNullOrWhiteSpace(appointment.Reason))
        {
            return "Укажите причину обращения";
        }
        if (appointment.Time <= DateTime.Now)
        {
            return "Время приёма должно быть в будущем";
        }
        if (Appointments.Any(a => a.DoctorName == appointment.DoctorName && a.Time == appointment.Time && a.Id != ignoreId))
        {
            return "Этот врач уже занят в указанное время. Выберите другое время";
        }
        return null;
    }
}
