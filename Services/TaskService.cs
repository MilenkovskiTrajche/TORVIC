using TaskTracker.Models;
using System.Linq;

namespace TaskTracker.Services
{
    public class TaskService
    {
        private List<TaskItem> tasks = new();

        public void AddTask(TaskItem task) => tasks.Add(task);
        public void DeleteTask(TaskItem task) => tasks.Remove(task);
        public void ToggleComplete(TaskItem task) => task.IsCompleted = !task.IsCompleted;

        public List<TaskItem> FilterTasks(string filter)
        {
            return filter switch
            {
                "Completed" => tasks.Where(t => t.IsCompleted).ToList(),
                "Active" => tasks.Where(t => !t.IsCompleted).ToList(),
                _ => tasks.ToList(),
            };
        }

        public int ActiveCount() => tasks.Count(t => !t.IsCompleted);
    }
}
