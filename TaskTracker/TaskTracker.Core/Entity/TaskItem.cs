namespace TaskTracker.Core.Entity;

public class TaskItem
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Title { get; private set; }
    public string Description { get; private set; }
    public bool IsCompleted { get; private set; }

    public TaskItem(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        Title = title;
        Description = description;
        IsCompleted = false;
    }

    public void MarkComplete() => IsCompleted = true;

}