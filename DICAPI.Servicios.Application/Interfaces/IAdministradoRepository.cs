
using DICAPI.Servicios.Domain.Entities;

namespace DICAPI.Servicios.Application.Interfaces;

public interface IAdministradoRepository
{
    /// <summary>
    /// Obtiene de la base de datos la lista de administrados según los filtros del SP.
    /// </summary>
    Task<IEnumerable<Administrado>> ObtenerAsync(
        long? idAdministrado = null,
        string? numTipoDocumento = null,
        string? emailAdministrado = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene de la base de datos un administrado por su llave primaria (bigint).
    /// </summary>
    Task<Administrado?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default);
    // NUEVO MÉTODO
    Task<IEnumerable<DetalleDeuda>> ObtenerDeudasPendientesAsync(long idAdministrado, CancellationToken cancellationToken = default);
}