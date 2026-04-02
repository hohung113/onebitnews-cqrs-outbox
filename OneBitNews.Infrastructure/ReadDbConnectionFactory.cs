using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OneBitNews.Application.Common.Interfaces;
using System.Data;

namespace OneBitNews.Infrastructure
{
    public class ReadDbConnectionFactory : IReadDbConnectionFactory
    {
        private readonly IConfiguration _config;

        public ReadDbConnectionFactory(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_config.GetConnectionString("ReadDb"));
        }
    }
}
