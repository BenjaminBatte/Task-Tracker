namespace TaskTracker.Core.DTOs;

public class TaskItemDto
{
    public string Title { get; set; }
    public string Description { get; set; }

    public TaskItemDto(string title, string description)
    {
        Title = title;
        Description = description;
    }
}