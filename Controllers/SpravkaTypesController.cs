
using MedicalApi.Models;
using MedicalApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpravkaTypesController : ControllerBase
{
    private readonly ISpravkaTypeRepository _repository;

    public SpravkaTypesController(
        ISpravkaTypeRepository repository)
    {
        _repository = repository;
    }

    // GET: api/spravkatypes
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var types = await _repository.GetAllAsync();

        return Ok(types);
    }

    // GET: api/spravkatypes/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var type = await _repository.GetByIdAsync(id);

        if (type == null)
            return NotFound("Вид справки не найден");

        return Ok(type);
    }

    // POST: api/spravkatypes
    [HttpPost]
    public async Task<IActionResult> Create(SpravkaType type)
    {
        if (type.Price < 0 || type.ValidDays <= 0)
            return BadRequest("Некорректная цена или срок действия");

        var newType = await _repository.AddAsync(type);

        return CreatedAtAction(
            nameof(GetById),
            new { id = newType.Id },
            newType
        );
    }

    // PUT: api/spravkatypes/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromRoute] int id, SpravkaType type)
    {
        if (id != type.Id)
            return BadRequest("ID не совпадают");

        if (type.Price < 0 || type.ValidDays <= 0)
            return BadRequest("Некорректная цена или срок действия");

        var updated = await _repository.UpdateAsync(type);

        if (!updated)
            return NotFound("Вид справки не найден");

        return Ok("Вид справки успешно обновлён");
    }

    // DELETE: api/spravkatypes/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var type = await _repository.GetByIdAsync(id);

        if (type == null)
            return NotFound("Вид справки не найден");

        var hasSpravkas =
            await _repository.HasIssuedSpravkasAsync(id);

        if (hasSpravkas)
            return Conflict(
                "Нельзя удалить вид справки, по которому уже выдавались справки");

        await _repository.DeleteAsync(id);

        return NoContent();
    }
}
