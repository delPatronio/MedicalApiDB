using MedicalApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    // Временно публичный: к нему обращаются другие контроллеры, пока нет базы данных
    public static List<Patient> Patients = new List<Patient>
    {
        new Patient { Id = 1, Name = "Тынай Качыбеков", Gender = "М", BirthDate = new DateTime(2000, 5, 15), Phone = "+996501400430", Address = "Бишкек, ул. Ленина 1", PolicyNumber = "P-0001" },
        new Patient { Id = 2, Name = "Каныкей Кыдыкбекова", Gender = "Ж", BirthDate = new DateTime(1985, 3, 2), Phone = "+996701765432", Address = "Бишкек, ул. Мира 5", PolicyNumber = "P-0002", HasAllergy = true },
        new Patient { Id = 3, Name = "Эмир Умаров", Gender = "М", BirthDate = new DateTime(2012, 9, 30), Phone = "+996701999887", Address = "Бишкек, ул. Абая 10", PolicyNumber = "P-0003" },
    };

    // Счётчик, а не Count + 1: после удаления номера не повторяются
    private static int _nextId = 4;

    [HttpGet]
    public List<Patient> GetAll()
    {
        return Patients;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Patient), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Patient> GetById([FromRoute] int id)
    {
        Patient? patient = Patients.FirstOrDefault(p => p.Id == id);

        if (patient == null)
        {
            return NotFound();
        }

        return Ok(patient);
    }

    [HttpGet("{id}/spravki")]
    [ProducesResponseType(typeof(List<Spravka>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<Spravka>> GetSpravki(int id)
    {
        if (!Patients.Any(p => p.Id == id))
        {
            return NotFound();
        }
        return SpravkiController.Spravki.Where(s => s.PatientId == id).ToList();
    }

    [HttpPost]
    [ProducesResponseType(typeof(Patient), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Patient> Create(Patient patient)
    {
        string? error = Validate(patient);
        if (error != null)
        {
            return BadRequest(error);
        }

        patient.Id = _nextId++;
        Patients.Add(patient);
        return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Patient), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Patient> Update([FromRoute] int id, Patient patient)
    {
        Patient? existing = Patients.FirstOrDefault(p => p.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        string? error = Validate(patient);
        if (error != null)
        {
            return BadRequest(error);
        }

        existing.Name = patient.Name;
        existing.BirthDate = patient.BirthDate;
        existing.Phone = patient.Phone;
        existing.Address = patient.Address;
        existing.PolicyNumber = patient.PolicyNumber;
        existing.HasAllergy = patient.HasAllergy;
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete([FromRoute] int id)
    {
        Patient? patient = Patients.FirstOrDefault(p => p.Id == id);
        if (patient == null)
        {
            return NotFound();
        }

        // Решение: вместе с пациентом удаляем его справки и записи на приём,
        // чтобы не осталось ссылок на несуществующего человека
        SpravkiController.Spravki.RemoveAll(s => s.PatientId == id);
        AppointmentsController.Appointments.RemoveAll(a => a.PatientId == id);
        Patients.Remove(patient);
        return NoContent();
    }
    

    // Возвращает текст ошибки или null, если данные верные
    private static string? Validate(Patient patient)
    {
        if (string.IsNullOrWhiteSpace(patient.Name))
        {
            return "Укажите ФИО пациента";
        }
        if (patient.Name.Length < 2 || patient.Name.Length > 100)
        {
            return "ФИО должно быть длиной от 2 до 100 символов";
        }
        if (patient.BirthDate > DateTime.Now)
        {
            return "Дата рождения не может быть в будущем";
        }
        if (patient.BirthDate.Year < 1900)
        {
            return "Проверьте дату рождения: она не указана или слишком ранняя";
        }
        if (patient.Phone.Count(char.IsDigit) < 10)
        {
            return "Телефон должен содержать не меньше 10 цифр";
        }
        if (string.IsNullOrWhiteSpace(patient.PolicyNumber))
        {
            return "Укажите номер полиса";
        }
        return null;
    }
}
