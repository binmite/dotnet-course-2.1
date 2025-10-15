namespace dotnet_course_2._1
{
    public class DatabaseConstants
    {
        public const string ConnectionString = "Server=localhost\\MSSQLSERVER04;Database=dotnet course;Trusted_Connection=True;TrustServerCertificate=True;";

        public const string GetAllQuery = "SELECT * FROM Tasks";

        public const string AddTaskQuery = @"INSERT INTO Tasks (Title, Description, IsCompleted, CreatedAt)
                             VALUES (@Title, @Description, @IsCompleted, @CreatedAt)";

        public const string UpdateQuery = "UPDATE Tasks SET IsCompleted = @IsCompleted WHERE Id = @Id";

        public const string DeleteQuery = "DELETE FROM Tasks WHERE Id = @Id";
    }
}
