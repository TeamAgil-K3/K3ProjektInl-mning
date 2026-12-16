using EventFlow.Models;

namespace EventFlow.Queries;

public static class EventQueries
{
    public static IReadOnlyList<Event> GetUpcomingEvents(
        IEnumerable<Event> events,
        DateTime currentTime,
        string? category = null)
    {
        var query = events
            .Where(e => e.StartTime >= currentTime)
            .OrderBy(e => e.StartTime);

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim();
            query = query
                .Where(e => string.Equals(e.Category, normalizedCategory, StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.StartTime);
        }

        return query.ToList();
    }
}