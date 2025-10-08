using System.Text.Json.Serialization;

namespace FirstBlazorProject.Client.Models
{
    public enum TaskStatus { Pending, InProgress, Completed, Overdue }
    public enum TaskPriority { Low, Medium, High, Critical }

    public class TaskModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TaskPriority Priority { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public TaskStatus Status { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
