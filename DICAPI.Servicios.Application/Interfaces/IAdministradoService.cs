using DICAPI.Servicios.Domain.Entities;

namespace DICAPI.Servicios.Application.Interfaces;

public interface IAdministradoService
{
    /// <summary>
    /// Obtiene una lista de administrados filtrada por ID, número de documento o email.
    /// </summary>
    Task<IEnumerable<Administrado>> ObtenerAsync(
        long? idAdministrado = null,
        string? numTipoDocumento = null,
        string? emailAdministrado = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un administrado específico por su identificador único (Id_Administrado).
    // </summary>
    Task<Administrado?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default);
    // NUEVO MÉTODO
    Task<IEnumerable<DetalleDeuda>> ObtenerDeudasPendientesAsync(long idAdministrado, CancellationToken cancellationToken = default);
}