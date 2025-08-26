using TaskTracker.Core.Entity;

namespace TaskTracker.Core.Interfaces
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem Add(TaskItem task);
        TaskItem? GetById(Guid id);
        void Update(TaskItem task);
        void Delete(Guid id);
    }
}
