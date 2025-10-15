using System.Data;

namespace dotnet_course_2._1.SqlConnectionFactory
{
    public interface ISqlConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
