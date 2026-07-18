
using DICAPI.Servicios.Application.Interfaces;
using DICAPI.Servicios.Domain.Entities;

namespace DICAPI.Servicios.Application.Services;

public sealed class AdministradoService : IAdministradoService
{
    private readonly IAdministradoRepository _repository;

    public AdministradoService(IAdministradoRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Administrado>> ObtenerAsync(
        long? idAdministrado = null,
        string? numTipoDocumento = null,
        string? emailAdministrado = null,
        CancellationToken cancellationToken = default)
    {
        return await _repository.ObtenerAsync(idAdministrado, numTipoDocumento, emailAdministrado, cancellationToken);
    }

    public async Task<Administrado?> ObtenerPorIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _repository.ObtenerPorIdAsync(id, cancellationToken);
    }
    public async Task<IEnumerable<DetalleDeuda>> ObtenerDeudasPendientesAsync(long idAdministrado, CancellationToken cancellationToken = default)
    {
        return await _repository.ObtenerDeudasPendientesAsync(idAdministrado, cancellationToken);
    }
}