using System.Collections.Generic;
using System.Threading.Tasks;
using DICAPI.Servicios.Domain.Entities;

namespace DICAPI.Servicios.Domain.Interfaces;

public interface IAdministradoRepository
{
    /// <summary>
    /// Obtiene una lista de administrados filtrada por ID, número de documento o email.
    /// Todos los parámetros son opcionales.
    /// </summary>
    Task<IEnumerable<Administrado>> ObtenerAsync(long? idAdministrado = null,string? numTipoDocumento = null,string? emailAdministrado = null);
    /// <summary>
    /// Obtiene un administrado específico por su identificador único.
    /// </summary>
    Task<Administrado?> ObtenerPorIdAsync(long id);
}