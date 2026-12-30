using System.Text.Json.Serialization;
namespace TaskTracker.Models;
// ABSTRACT base class. Named WorkItem because C# already has a class called Task.
// The attributes below let JSON remember which subclass each record is.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
[JsonDerivedType(typeof(BugTask), "bug")]
public abstract class WorkItem
{
    // ENCAPSULATION: private setters, so values change only through methods.
    [JsonInclude] public int Id { get; private set; }
    [JsonInclude] public string Title { get; private set; } = "";
    [JsonInclude] public string Assignee { get; private set; } = "";
    [JsonInclude] public DateTime DueDate { get; private set; }
    [JsonInclude] public Priority Priority { get; private set; }
    [JsonInclude] public WorkStatus Status { get; private set; } = WorkStatus.ToDo;
    // Used only by the JSON loader.
    protected WorkItem() { }
    protected WorkItem(int id, string title, string assignee, DateTime dueDate, Priority priority)
    {
        if (id <= 0) throw new ArgumentException("ID must be a positive number.");
        Id = id;
        Update(title, assignee, dueDate, priority);
    }
    // Each subclass must give its own type name (POLYMORPHISM).
    [JsonIgnore] public abstract string TypeName { get; }
    public void Update(string title, string assignee, DateTime dueDate, Priority priority)
    {
        // Validate everything BEFORE changing anything.
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(assignee)) throw new ArgumentException("Assignee is required.");
        if (!Enum.IsDefined(priority)) throw new ArgumentException("Invalid priority.");
        Title = title.Trim();
        Assignee = assignee.Trim();
        DueDate = dueDate.Date;
        Priority = priority;
    }
    public void ChangeStatus(WorkStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Invalid status.");
        Status = status;
    }
    // "today" is a parameter so unit tests can choose any date.
    public bool IsOverdue(DateTime today) => Status != WorkStatus.Done && DueDate.Date < today.Date;
    // VIRTUAL: subclasses can add their own details.
    public virtual string Describe() =>
    $"#{Id} [{TypeName}] {Title} | {Assignee} | due {DueDate:yyyy-MM-dd} | {Priority} | {Status}";