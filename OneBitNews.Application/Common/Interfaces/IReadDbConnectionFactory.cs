using System.Data;

namespace OneBitNews.Application.Common.Interfaces
{
    public interface IReadDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
