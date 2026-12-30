using System.Text.Json.Serialization;
namespace TaskTracker.Models;

public class BugTask : WorkItem
{
    // Empty constructor is needed to load from JSON.
    public BugTask() { }
    public BugTask(int id, string title, string assignee, DateTime dueDate, Priority priority)
    : base(id, title, assignee, dueDate, priority) { }
    [JsonIgnore] public override string TypeName => "Bug";
    // POLYMORPHISM: same method name, different result for bugs.
    public override string Describe() =>
    base.Describe() + (Priority == Priority.High && Status != WorkStatus.Done ? " ** URGENT BUG **" :
   "");
}
