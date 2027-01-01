sing TaskTracker.Models;
namespace TaskTracker.Interfaces;
// REPOSITORY PATTERN: the program does not care HOW data is stored.
public interface ITaskRepository
{
    List<WorkItem> Load();
    void Save(IEnumerable<WorkItem> items);
}