using To_Do_List.Models;

namespace To_Do_List.Services
{
    public interface ITaskService
    {
        IEnumerable<TodoTask> GetAllTasks();
        TodoTask? GetTaskById(int id);
        TodoTask CreateTask(CreateTaskRequest request);
        TodoTask? UpdateTask(int id, UpdateTaskRequest request);
        bool DeleteTask(int id);
        void InitializeSampleData();
    }

    public class TaskService : ITaskService
    {
        private readonly List<TodoTask> _tasks = new();
        private int _nextId = 1;

        public IEnumerable<TodoTask> GetAllTasks()
        {
            return _tasks;
        }

        public TodoTask? GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public TodoTask CreateTask(CreateTaskRequest request)
        {
            var task = new TodoTask
            {
                Id = _nextId++,
                Title = request.Title,
                Status = "Pendiente",
                CreatedAt = DateTime.Now
            };

            _tasks.Add(task);
            return task;
        }

        public TodoTask? UpdateTask(int id, UpdateTaskRequest request)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return null;

            task.Title = request.Title;
            task.Status = request.Status;

            // Si la tarea se marca como completada, actualizar CompletedAt
            if (request.Status == "Completada" && task.CompletedAt == null)
            {
                task.CompletedAt = DateTime.Now;
            }
            else if (request.Status == "Pendiente")
            {
                task.CompletedAt = null;
            }

            return task;
        }

        public bool DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return false;

            return _tasks.Remove(task);
        }

        public void InitializeSampleData()
        {
            if (_tasks.Any()) return; // Solo inicializar si no hay tareas

            var sampleTasks = new[]
            {
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Completar proyecto de API REST",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-5)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Estudiar patrones de diseño",
                    Status = "Completada",
                    CreatedAt = DateTime.Now.AddDays(-10),
                    CompletedAt = DateTime.Now.AddDays(-2)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Revisar documentación de Swagger",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-3)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Implementar validaciones de datos",
                    Status = "Completada",
                    CreatedAt = DateTime.Now.AddDays(-7),
                    CompletedAt = DateTime.Now.AddDays(-1)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Crear tests unitarios",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-2)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Optimizar consultas de base de datos",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-1)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Configurar CI/CD pipeline",
                    Status = "Completada",
                    CreatedAt = DateTime.Now.AddDays(-15),
                    CompletedAt = DateTime.Now.AddDays(-5)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Realizar code review",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-4)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Actualizar dependencias del proyecto",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-6)
                },
                new TodoTask
                {
                    Id = _nextId++,
                    Title = "Preparar presentación del proyecto",
                    Status = "Pendiente",
                    CreatedAt = DateTime.Now.AddDays(-8)
                }
            };

            _tasks.AddRange(sampleTasks);
        }
    }
}
