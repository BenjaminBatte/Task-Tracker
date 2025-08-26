using Microsoft.EntityFrameworkCore;
using TaskTracker.Core.Entity;
using TaskTracker.Core.Interfaces;
using TaskTracker.Infrastructure.Data;

namespace TaskTracker.Infrastructure.Repositories
{
    public class EfTaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;

        public EfTaskRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TaskItem> GetAll() => _context.Tasks.ToList();

        public TaskItem Add(TaskItem task)
        {
            _context.Tasks.Add(task);
            _context.SaveChanges();
            return task;
        }

        public TaskItem? GetById(Guid id) => _context.Tasks.Find(id);

        public void Update(TaskItem task)
        {
            _context.Tasks.Update(task);
            _context.SaveChanges();
        }

        public void Delete(Guid id)
        {
            var task = GetById(id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                _context.SaveChanges();
            }
        }
    }
}