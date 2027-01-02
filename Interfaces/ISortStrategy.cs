using TaskTracker.Models;
namespace TaskTracker.Interfaces;
// STRATEGY PATTERN: each way of sorting is a separate, swappable class.
public interface ISortStrategy
{
    string Name { get; }
    List<WorkItem> Sort(IEnumerable<WorkItem> items);
}
