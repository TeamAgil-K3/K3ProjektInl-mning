using EventFlow.Models;

namespace EventFlow.Services;

public class EventService
{
    public List<Event> FilterEvents(
        List<Event> events,
        string? category,
        string? location)
    {
        // Filtrera efter kategori och plats
        return events
            .Where(e =>
                (string.IsNullOrWhiteSpace(category) ||
                 e.Category.Equals(
                     category.Trim(),
                     StringComparison.OrdinalIgnoreCase))
                &&
                (string.IsNullOrWhiteSpace(location) ||
                 e.Location.Equals(
                     location.Trim(),
                     StringComparison.OrdinalIgnoreCase))
            )
            .ToList();
    }
}