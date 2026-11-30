using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PRONAT.Utility
{
    public class ConnectionUtils
    {
        private static string _connectionString =
            Environment.GetEnvironmentVariable("PRONAT_CONNECTION_STRING") ?? string.Empty;

        public static void Initialize(IConfiguration configuration)
        {
            var fromConfig = configuration.GetConnectionString("cadenaSQL");
            if (!string.IsNullOrWhiteSpace(fromConfig))
            {
                _connectionString = fromConfig;
            }
        }

        public static async Task<SqlConnection> GetOpenConnection()
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            return connection;
        }

        public static DynamicParameters GetDefaultParameters()
        {
            return new DynamicParameters();
        }

        public static string GetConnStr()
        {
            return _connectionString;
        }
    }
}