Запрос для создания таблицы:

CREATE TABLE Tasks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255),
    Description NVARCHAR(MAX),
    IsCompleted BIT,
    CreatedAt DATETIME
);
