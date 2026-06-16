using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DICAPI.Servicios.Infrastructure.Context
{
    public class DapperContext
    {
        private readonly string _connectionString;
        public DapperContext(IConfiguration configuration)
            => _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
