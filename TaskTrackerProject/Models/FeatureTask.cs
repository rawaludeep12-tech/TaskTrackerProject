using System.Text.Json.Serialization;
namespace TaskTracker.Models;
// INHERITANCE: a FeatureTask "is a" WorkItem.
public class FeatureTask : WorkItem
{
    // Empty constructor is needed to load from JSON.
    public FeatureTask() { }
    public FeatureTask(int id, string title, string assignee, DateTime dueDate, Priority priority)
    : base(id, title, assignee, dueDate, priority) { }
    [JsonIgnore] public override string TypeName => "Feature";
}