using TaskTracker.Models;
namespace TaskTracker.Services;

public static class SearchAlgorithms
{
    // BINARY SEARCH: O(log n). The list MUST already be sorted by ID.
    public static WorkItem? BinarySearchById(IReadOnlyList<WorkItem> sorted, int id)
    {
        int low = 0, high = sorted.Count - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (sorted[mid].Id == id) return sorted[mid];
            if (sorted[mid].Id < id) low = mid + 1; // search right half
            else high = mid - 1; // search left half
        }
        return null; // not found
    }
    // LINEAR SEARCH: O(n). Checks every item; works on unsorted data.
    public static List<WorkItem> LinearSearch(IEnumerable<WorkItem> items, string keyword)
    {
        var results = new List<WorkItem>();
        foreach (var item in items)
        {
            if (item.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            item.Assignee.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                results.Add(item);
        }
        return results;
    }
}
