using Dapper;
using dotnet_course_2._1.Models;
using dotnet_course_2._1.SqlConnectionFactory;

namespace dotnet_course_2._1
{
    public class DbTaskRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public DbTaskRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Models.DbTask> GetAll()
        {
            using var connection = _connectionFactory.CreateConnection();

            return connection.Query<DbTask>(DatabaseConstants.GetAllQuery);
        }

        public void Add(DbTask dbTask)
        {
            using var connection = _connectionFactory.CreateConnection();

            connection.Execute(DatabaseConstants.AddTaskQuery, dbTask);
        }

        public void UpdateStatus(int id, bool isCompleted)
        {
            using var connection = _connectionFactory.CreateConnection();

            connection.Execute(DatabaseConstants.UpdateQuery, new { Id = id, IsCompleted = isCompleted });
        }

        public void Delete(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            connection.Execute(DatabaseConstants.DeleteQuery, new { Id = id });
        }
    }
}
