using Dapper;
using DICAPI.Servicios.Application.Interfaces;
using DICAPI.Servicios.Domain.Entities;
using DICAPI.Servicios.Infrastructure.Context;
using System.Data;


namespace DICAPI.Servicios.Infrastructure.Repositories;

public sealed class AdministradoRepository : IAdministradoRepository
{
    private readonly DapperContext _context;

    public AdministradoRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Administrado>> ObtenerAsync(
        long? idAdministrado = null,
        string? numTipoDocumento = null,
        string? emailAdministrado = null,
        CancellationToken cancellationToken = default) 
    {
        const string spName = "[dbo].[usp_Administrado_Obtener]";

        var parameters = new DynamicParameters();
        parameters.Add("@Id_Administrado", idAdministrado, DbType.Int64);
        parameters.Add("@Num_TipoDocumento", numTipoDocumento, DbType.AnsiString, size: 15);
        parameters.Add("@Email_Administrado", emailAdministrado, DbType.String, size: 50);

        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<Administrado>(new CommandDefinition(
            spName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken)); 
    }

    public async Task<Administrado?> ObtenerPorIdAsync(long id,
        CancellationToken cancellationToken = default)
    {
        const string spName = "[dbo].[usp_Administrado_Obtener]";

        // Para obtener por ID, reutilizamos el SP enviándole únicamente ese parámetro
        var parameters = new DynamicParameters();
        parameters.Add("@Id_Administrado", id, DbType.Int64);

        using var connection = _context.CreateConnection();

        return await connection.QuerySingleOrDefaultAsync<Administrado>(new CommandDefinition(
            spName,
            parameters,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
            ));
    }
}