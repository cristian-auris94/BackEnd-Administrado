using DICAPI.Servicios.Api;
using DICAPI.Servicios.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DICAPI.Servicios.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("strict")]
public sealed class AdministradoController : ControllerBase
{
    private readonly IAdministradoService _service;

    public AdministradoController(IAdministradoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Obtiene una lista de administrados según los filtros ingresados.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse>> Get(
        [FromQuery] long? idAdministrado,
        [FromQuery] string? numTipoDocumento,
        [FromQuery] string? emailAdministrado,
        CancellationToken cancellationToken)
    {
        // Validación opcional: Evitar que pinchen el endpoint totalmente vacío
        if (idAdministrado == null && string.IsNullOrWhiteSpace(numTipoDocumento) && string.IsNullOrWhiteSpace(emailAdministrado))
        {
            return BadRequest(ApiResponse.Fail("Debe ingresar al menos un parámetro de búsqueda."));
        }

        // Validación de longitud mínima solo si deciden buscar por número de documento
        if (!string.IsNullOrWhiteSpace(numTipoDocumento) && numTipoDocumento.Trim().Length < 3)
        {
            return BadRequest(ApiResponse.Fail("El número de documento debe tener al menos 3 caracteres."));
        }

        var result = await _service.ObtenerAsync(idAdministrado, numTipoDocumento?.Trim(), emailAdministrado?.Trim(), cancellationToken);
        return Ok(ApiResponse.Ok("Administrados encontrados", result));
    }
    /// <summary>
    /// Obtiene un administrado específico por su ID único.
    /// </summary>
    [HttpGet("{id:long}")]
    public async Task<ActionResult<ApiResponse>> ObtenerPorIdAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse.Fail("El ID del administrado debe ser mayor a cero."));
        }

        var result = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (result is null)
        {
            return NotFound(ApiResponse.Fail("Administrado no encontrado"));
        }

        return Ok(ApiResponse.Ok("Detalle del administrado obtenido", result));
    }
    
    [HttpGet("{idAdministrado:long}/deudas-pendientes")]
    public async Task<ActionResult<ApiResponse>> ObtenerDeudasPendientes([FromRoute] long idAdministrado, CancellationToken cancellationToken)
    {
        if (idAdministrado <= 0)
        {
            return BadRequest(ApiResponse.Fail("El ID del administrado debe ser válido."));
        }

        var result = await _service.ObtenerDeudasPendientesAsync(idAdministrado, cancellationToken);
        return Ok(ApiResponse.Ok("Deudas pendientes obtenidas con éxito", result));
    }
}