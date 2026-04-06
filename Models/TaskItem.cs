namespace TaskTracker.Models
{
    public class TaskItem
    {
        public string Title { get; set; } = "";
        public string StartDate { get; set; } = "";
        public string DueDate { get; set; } = "";
        public bool IsCompleted { get; set; } = false;
    }

}
