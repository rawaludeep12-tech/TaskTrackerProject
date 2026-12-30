namespace TaskTracker.Models;

public enum TaskKind { Feature = 1, Bug = 2 }
// FACTORY PATTERN: one place decides which class to create.
public static class WorkItemFactory
{
    public static WorkItem Create(TaskKind kind, int id, string title, string assignee,
    DateTime dueDate, Priority priority) => kind switch
    {
        TaskKind.Feature => new FeatureTask(id, title, assignee, dueDate, priority),
        TaskKind.Bug => new BugTask(id, title, assignee, dueDate, priority),
        _ => throw new ArgumentException("Unknown task type.")
    };
}
