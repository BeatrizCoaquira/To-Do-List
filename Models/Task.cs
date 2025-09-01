namespace To_Do_List.Models
{
    public class TodoTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = "Pendiente";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
    }

    public class CreateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
    }

    public class UpdateTaskRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
