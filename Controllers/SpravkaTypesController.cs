using MedicalApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class SpravkaTypesController : ControllerBase
{
    public static List<SpravkaType> Types = new List<SpravkaType>
    {
        new SpravkaType { Id = 1, Name = "Справка 083", Price = 100, ValidDays = 365, NeedsDoctorExam = true, ForChildren = false },
        new SpravkaType { Id = 2, Name = "Санитарная книжка", Price = 750, ValidDays = 365, NeedsDoctorExam = true, ForChildren = false },
        new SpravkaType { Id = 3, Name = "Справка в бассейн", Price = 300, ValidDays = 30, NeedsDoctorExam = false, ForChildren = false },
        new SpravkaType { Id = 4, Name = "Справка в детский лагерь", Price = 400, ValidDays = 60, NeedsDoctorExam = true, ForChildren = true },
    };

    private static int _nextId = 5;

    [HttpGet]
    public List<SpravkaType> GetAll()
    {
        return Types;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SpravkaType), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<SpravkaType> GetById([FromRoute] int id)
    {
        SpravkaType? type = Types.FirstOrDefault(t => t.Id == id);
        if (type == null)
        {
            return NotFound();
        }
        return Ok(type);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SpravkaType), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<SpravkaType> Create(SpravkaType type)
    {
        string? error = Validate(type, null);
        if (error != null)
        {
            return BadRequest(error);
        }

        type.Id = _nextId++;
        Types.Add(type);
        return CreatedAtAction(nameof(GetById), new { id = type.Id }, type);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SpravkaType), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<SpravkaType> Update([FromRoute] int id, SpravkaType type)
    {
        SpravkaType? existing = Types.FirstOrDefault(t => t.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        string? error = Validate(type, id);
        if (error != null)
        {
            return BadRequest(error);
        }

        existing.Name = type.Name;
        existing.Price = type.Price;
        existing.ValidDays = type.ValidDays;
        existing.NeedsDoctorExam = type.NeedsDoctorExam;
        existing.ForChildren = type.ForChildren;
        return Ok(existing);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public ActionResult Delete([FromRoute] int id)
    {
        SpravkaType? type = Types.FirstOrDefault(t => t.Id == id);
        if (type == null)
        {
            return NotFound();
        }

        // Решение: вид, по которому уже выписаны справки, удалять нельзя
        if (SpravkiController.Spravki.Any(s => s.SpravkaTypeId == id))
        {
            return Conflict("Нельзя удалить вид справки: по нему уже выписаны справки");
        }

        Types.Remove(type);
        return NoContent();
    }

    // ignoreId нужен для PUT: при редактировании вид не должен конфликтовать сам с собой
    private static string? Validate(SpravkaType type, int? ignoreId)
    {
        if (string.IsNullOrWhiteSpace(type.Name))
        {
            return "Укажите название справки";
        }
        if (type.Name.Length > 100)
        {
            return "Название справки не должно быть длиннее 100 символов";
        }
        if (type.Price <= 0)
        {
            return "Цена должна быть больше 0";
        }
        if (type.ValidDays <= 0)
        {
            return "Срок действия (validDays) должен быть больше 0 дней";
        }
        if (Types.Any(t => t.Name.ToLower() == type.Name.ToLower() && t.Id != ignoreId))
        {
            return "Вид справки с таким названием уже есть в каталоге";
        }
        return null;
    }
}
