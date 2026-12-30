namespace TaskTracker.Models;

// Enums limit values to a fixed list.
// A higher priority number means more urgent (used when sorting).
public enum Priority { Low = 1, Medium = 2, High = 3 }

public enum WorkStatus { ToDo = 1, InProgress = 2, Done = 3 }