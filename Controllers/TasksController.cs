using Microsoft.AspNetCore.Mvc;
using To_Do_List.Models;
using To_Do_List.Services;

namespace To_Do_List.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Obtiene todas las tareas
        /// </summary>
        /// <returns>Lista de todas las tareas</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<TodoTask>> GetTasks()
        {
            var tasks = _taskService.GetAllTasks();
            return Ok(tasks);
        }

        /// <summary>
        /// Obtiene una tarea específica por su ID
        /// </summary>
        /// <param name="id">ID de la tarea</param>
        /// <returns>La tarea encontrada</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TodoTask> GetTask(int id)
        {
            var task = _taskService.GetTaskById(id);
            if (task == null)
            {
                return NotFound($"Tarea con ID {id} no encontrada");
            }

            return Ok(task);
        }

        /// <summary>
        /// Crea una nueva tarea
        /// </summary>
        /// <param name="request">Datos de la nueva tarea</param>
        /// <returns>La tarea creada</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<TodoTask> CreateTask(CreateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("El título de la tarea es requerido");
            }

            var task = _taskService.CreateTask(request);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        /// <summary>
        /// Actualiza una tarea existente
        /// </summary>
        /// <param name="id">ID de la tarea a actualizar</param>
        /// <param name="request">Datos actualizados de la tarea</param>
        /// <returns>La tarea actualizada</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TodoTask> UpdateTask(int id, UpdateTaskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return BadRequest("El título de la tarea es requerido");
            }

            if (request.Status != "Pendiente" && request.Status != "Completada")
            {
                return BadRequest("El estado debe ser 'Pendiente' o 'Completada'");
            }

            var task = _taskService.UpdateTask(id, request);
            if (task == null)
            {
                return NotFound($"Tarea con ID {id} no encontrada");
            }

            return Ok(task);
        }

        /// <summary>
        /// Elimina una tarea
        /// </summary>
        /// <param name="id">ID de la tarea a eliminar</param>
        /// <returns>Sin contenido</returns>
        [HttpDelete("{id}")]

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteTask(int id)
        {
            var deleted = _taskService.DeleteTask(id);
            if (!deleted)
            {
                return NotFound($"Tarea con ID {id} no encontrada");
            }

            return NoContent();
        }

        /// <summary>
        /// Inicializa la aplicación con datos de ejemplo
        /// </summary>
        /// <returns>Mensaje de confirmación</returns>
        [HttpPost("initialize")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult InitializeSampleData()
        {
            _taskService.InitializeSampleData();
            return Ok(new { message = "Datos de ejemplo inicializados correctamente. Se han creado 10 tareas de prueba." });
        }
    }
}
