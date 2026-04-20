Console.WriteLine("FieldDesignDemo8");
Console.WriteLine("----------------");

TaskItem task = new("Prepare lesson slides");

Console.WriteLine("Initial task:");
task.PrintStatus();

Console.WriteLine();
Console.WriteLine("Renaming task...");
task.Rename("Prepare lesson slides for Thursday");
task.PrintStatus();

Console.WriteLine();
Console.WriteLine("Marking task as completed...");
task.MarkCompleted();
task.PrintStatus();

Console.WriteLine();
Console.WriteLine("Reopening task...");
task.Reopen();
task.PrintStatus();

public class TaskItem
{
    // Do not expose fields directly.
    // Let the object control its own changes through behavior methods.
    private string _title;
    private bool _isCompleted;
    private DateTime? _completedAt;

    public TaskItem(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.");
        }

        _title = title;
        _isCompleted = false;
        _completedAt = null;
    }

    public void MarkCompleted()
    {
        if (_isCompleted)
        {
            Console.WriteLine("The task is already completed.");
            return;
        }

        _isCompleted = true;
        _completedAt = DateTime.Now;
    }

    public void Reopen()
    {
        if (!_isCompleted)
        {
            Console.WriteLine("The task is already open.");
            return;
        }

        _isCompleted = false;
        _completedAt = null;
    }

    public void Rename(string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("New title is required.");
        }

        _title = newTitle;
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Completed: {_isCompleted}");
        Console.WriteLine(_completedAt.HasValue
            ? $"Completed At: {_completedAt.Value}"
            : "Completed At: Not completed");
    }
}
