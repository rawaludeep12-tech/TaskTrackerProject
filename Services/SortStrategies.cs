using TaskTracker.Interfaces;
using TaskTracker.Models;
namespace TaskTracker.Services;
// MANUAL algorithm: insertion sort. Time O(n^2), O(n) if already sorted.
public abstract class InsertionSortStrategy : ISortStrategy
{
    public abstract string Name { get; }
    // Subclasses say what "comes first" means.
    protected abstract int Compare(WorkItem a, WorkItem b);
    public List<WorkItem> Sort(IEnumerable<WorkItem> items)
    {
        var list = items.ToList(); // copy: original stays unchanged
        for (int i = 1; i < list.Count; i++)
        {
            WorkItem current = list[i];
            int j = i - 1;
            while (j >= 0 && Compare(list[j], current) > 0)
            {
                list[j + 1] = list[j]; // shift bigger item right
                j--;
            }
            list[j + 1] = current; // drop item into the gap
        }
        return list;
    }
}
public class SortByPriority : InsertionSortStrategy
{
    public override string Name => "Priority (manual insertion sort)";
    // b before a => High priority comes first.
    protected override int Compare(WorkItem a, WorkItem b) => b.Priority.CompareTo(a.Priority);
}
public class SortByDeadline : InsertionSortStrategy
{
    public override string Name => "Deadline (manual insertion sort)";
    protected override int Compare(WorkItem a, WorkItem b) => a.DueDate.CompareTo(b.DueDate);
}
// BUILT-IN sort, for comparison with the manual one. Average O(n log n).
public class BuiltInSortByDeadline : ISortStrategy
{
    public string Name => "Deadline (built-in List.Sort)";
    public List<WorkItem> Sort(IEnumerable<WorkItem> items)
    {
        var list = items.ToList();
        list.Sort((a, b) => a.DueDate.CompareTo(b.DueDate));
        return list;
    }
}
