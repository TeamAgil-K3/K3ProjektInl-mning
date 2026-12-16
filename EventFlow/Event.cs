namespace EventFlow.Models;

public class EventItem
{
    public int Id { get; }
    public string Title { get; }
    public string Description { get; }
    public DateTime StartTime { get; }
    public string Category { get; }
    public string Organizer { get; }
    public string Location { get; }

    public EventItem(
        int id,
        string title,
        string description,
        DateTime startTime,
        string category,
        string organizer,
        string location)
    {
        Id = id;
        Title = title;
        Description = description;
        StartTime = startTime;
        Category = category;
        Organizer = organizer;
        Location = location;
    }
}