using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PacientesController : ControllerBase
{
	private readonly PacienteService _service;

	public PacientesController(PacienteService service)
	{
		_service = service;
	}

	// Métodos HTTP (Get, Post, Put, Delete) los llenamos después
}