using MedicalApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SpravkiController : ControllerBase
{
    public static List<Spravka> Spravki = new List<Spravka>
    {
        new Spravka { Id = 1, PatientId = 1, SpravkaTypeId = 1, Name = "Справка 083", Price = 100, IssuedAt = new DateTime(2026, 10, 1) },
        new Spravka { Id = 2, PatientId = 1, SpravkaTypeId = 3, Name = "Справка в бассейн", Price = 300, IssuedAt = new DateTime(2026, 10, 15) },
        new Spravka { Id = 3, PatientId = 2, SpravkaTypeId = 2, Name = "Санитарная книжка", Price = 750, IssuedAt = new DateTime(2026, 10, 20) },
    };

    // БАГ ИЗ ЗАДАНИЯ 8: было _spravki.Count + 1. После удаления Count уменьшается,
    // и новая справка получает Id, который уже занят. Отдельный счётчик только растёт.
    private static int _nextId = 4;

    // GET /api/spravki?patientId=3&sortBy=price
    [HttpGet]
    public List<Spravka> GetAll(int? patientId, string? sortBy)
    {
        IEnumerable<Spravka> result = Spravki;

        if (patientId != null)
        {
            result = result.Where(s => s.PatientId == patientId);
        }

        if (sortBy == "price")
        {
            result = result.OrderBy(s => s.Price);
        }
        else if (sortBy == "date")
        {
            result = result.OrderBy(s => s.IssuedAt);
        }

        return result.ToList();
    }

    // Статистика для главврача
    [HttpGet("stats")]
    public object GetStats()
    {
        return new
        {
            Count = Spravki.Count,
            TotalSum = Spravki.Sum(s => s.Price)
        };
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Spravka), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Spravka> GetById([FromRoute] int id)
    {
        Spravka? spravka = Spravki.FirstOrDefault(s => s.Id == id);
        if (spravka == null)
        {
            return NotFound();
        }
        return Ok(spravka);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Spravka), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Spravka> Create(Spravka spravka)
    {
        string? error = Validate(spravka, out SpravkaType? type);
        if (error != null)
        {
            return BadRequest(error);
        }

        spravka.Id = _nextId++;
        spravka.Name = type!.Name;     // название и цена только из каталога
        spravka.Price = type.Price;
        spravka.IssuedAt = DateTime.Now;
        Spravki.Add(spravka);
        return CreatedAtAction(nameof(GetById), new { id = spravka.Id }, spravka);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Spravka), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Spravka> Update([FromRoute] int id, Spravka spravka)
    {
        Spravka? existing = Spravki.FirstOrDefault(s => s.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        string? error = Validate(spravka, out SpravkaType? type);
        if (error != null)
        {
            return BadRequest(error);
        }

        existing.PatientId = spravka.PatientId;
        existing.SpravkaTypeId = spravka.SpravkaTypeId;
        existing.Name = type!.Name;
        existing.Price = type.Price;
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete([FromRoute] int id)
    {
        Spravka? spravka = Spravki.FirstOrDefault(s => s.Id == id);
        if (spravka == null)
        {
            return NotFound();
        }

        Spravki.Remove(spravka);
        return NoContent();
    }

    private static string? Validate(Spravka spravka, out SpravkaType? type)
    {
        type = null;

        if (!PatientsController.Patients.Any(p => p.Id == spravka.PatientId))
        {
            return "Пациент с таким patientId не найден. Сначала создайте пациента: POST /api/patients";
        }

        type = SpravkaTypesController.Types.FirstOrDefault(t => t.Id == spravka.SpravkaTypeId);
        if (type == null)
        {
            return "Вид справки с таким spravkaTypeId не найден. Список видов: GET /api/SpravkaTypes";
        }

        return null;
    }
}
