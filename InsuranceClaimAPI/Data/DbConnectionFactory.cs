using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace InsuranceClaimAPI.Data
    {
    public class DbConnectionFactory
        {
        private readonly IConfiguration _config;

        public DbConnectionFactory(IConfiguration config)
            {
            _config = config;
            }

        public SqlConnection CreateConnection()
            {
            return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            }
        }
    }
