using dotnet_course_2._1.Models;

namespace dotnet_course_2._1
{
    public class Program
    {
        static DbTaskRepository repository;
        static void Main(string[] args)
        {
            var connectionFactory = new dotnet_course_2._1.SqlConnectionFactory.SqlConnectionFactory(DatabaseConstants.ConnectionString);
            repository = new DbTaskRepository(connectionFactory);

            while (true)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1. Просмотр всех задач");
                Console.WriteLine("2. Добавление новой задачи");
                Console.WriteLine("3. Обновление состояния задачи");
                Console.WriteLine("4. Удаление задачи по ID");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                switch (Choice(0, 4))
                {
                    case 1:
                        ViewAllTasks();
                        break;

                    case 2:
                        AddNewTask();
                        break;

                    case 3:
                        UpdateTaskStatus();
                        break;

                    case 4:
                        DeleteTaskById();
                        break;

                    case 0:
                        return;
                }
            }
        }

        static void DeleteTaskById()
        {
            Console.Write("Введите ID задачи для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int deleteId))
            {
                Console.WriteLine("Неверный формат ID.");
                return;
            }

            repository.Delete(deleteId);
            Console.WriteLine("Задача удалена.");
        }

        static void UpdateTaskStatus()
        {
            Console.Write("Введите ID задачи: ");
            if (!int.TryParse(Console.ReadLine(), out int updateId))
            {
                Console.WriteLine("Неверный формат ID.");
                return;
            }

            Console.Write("Новое состояние (true/false): ");
            if (!bool.TryParse(Console.ReadLine(), out bool newStatus))
            {
                Console.WriteLine("Неверный формат состояния.");
                return;
            }

            repository.UpdateStatus(updateId, newStatus);
            Console.WriteLine("Состояние обновлено.");
        }

        static void AddNewTask()
        {
            Console.Write("Заголовок: ");
            string title = Console.ReadLine();

            Console.Write("Описание: ");
            string description = Console.ReadLine();

            Console.Write("Завершена? (true/false): ");
            if (!bool.TryParse(Console.ReadLine(), out bool isCompleted))
            {
                Console.WriteLine("Неверный формат состояния.");
                return;
            }

            Console.Write("Дата создания (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime createdAt))
            {
                Console.WriteLine("Неверный формат даты.");
                return;
            }

            var newTask = new DbTask
            {
                Title = title,
                Description = description,
                IsCompleted = isCompleted,
                CreatedAt = createdAt
            };

            repository.Add(newTask);
            Console.WriteLine("Задача добавлена.");
        }

        static void ViewAllTasks()
        {
            var tasks = repository.GetAll();
            Console.WriteLine("Список задач:");
            foreach (var task in tasks)
            {
                Console.WriteLine($"ID: {task.Id}, Title: {task.Title}, Description: {task.Description}, Completed: {task.IsCompleted}, CreatedAt: {task.CreatedAt}");
            }
        }

        public static int Choice(int min, int max)
        {
            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) || choice < min || choice > max)
            {
                Console.WriteLine($"Пожалуйста, введите число от {min} до {max}:");
            }

            return choice;
        }
    }
}
