using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace MedicalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthTestController : ControllerBase
{
	[HttpGet("me")]
	public IActionResult GetMe()
	{
		return Ok(new
		{
			AccountId = User.FindFirst("sub")?.Value
				?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value,

			Login = User.Identity?.Name,

			Role = User.FindFirst(ClaimTypes.Role)?.Value,

			PatientId = User.FindFirst("patientId")?.Value
		});
	}

	[HttpGet("patient-only")]
	[Authorize(Roles = "Patient")]
	public IActionResult PatientOnly()
	{
		return Ok("Доступ разрешён пользователю с ролью Patient");
	}
}