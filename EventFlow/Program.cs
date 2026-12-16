namespace EventFlow;

class Program
{
    static void Main(string[] args)
    {

        // --------------- Test Code for EventDetail Class -----------------

        // Test if the Id exists in the dictionary and print the event details if found
        int idCheck = 99;

        List<EventDetail> eventDetails = new List<EventDetail>
        {
            new EventDetail(1, "Jazz", "Sundsvall", "Music", "A great jazz concert", new DateTime(2027, 6, 15)),
            new EventDetail(2, "Classical", "Stockholm", "Music", "A classical music performance", new DateTime(2027, 7, 20)),
            new EventDetail(3, "Rock", "Gothenburg", "Music", "A rock music festival", new DateTime(2027, 8, 10)),
            new EventDetail(4, "Pop", "Malmö", "Music", "A pop music concert", new DateTime(2027, 9, 5)),
            new EventDetail(5, "Hip Hop", "Uppsala", "Music", "A hip hop music event", new DateTime(2027, 10, 12)),
            new EventDetail(6, "Art Exhibition", "Stockholm", "Art", "An exhibition of contemporary art", new DateTime(2027, 11, 18)),
            new EventDetail(7, "Theater Play", "Gothenburg", "Theater", "A captivating theater performance", new DateTime(2027, 12, 3)),
            new EventDetail(8, "Film Festival", "Malmö", "Film", "A showcase of international films", new DateTime(2028, 1, 15)),
        };

        Dictionary<int, EventDetail> EventId = new Dictionary<int, EventDetail>();

        foreach (EventDetail eventdetail in eventDetails)
        {
            bool isAdded = EventId.TryAdd(eventdetail.EventId, eventdetail);
            if (!isAdded)
            {
                Console.WriteLine($"Event with ID {eventdetail.EventId} already exists.");
            }
        }

        if (EventId.TryGetValue(idCheck, out EventDetail? foundEvent))
        {
            Console.WriteLine($"Event with ID {idCheck} found:\n{foundEvent.GetEventDetail()}");

        }
        else
        {
            Console.WriteLine($"Event with ID {idCheck} not found.");
        }
        // --------------- End of Test Code for EventDetail Class -----------------
    }
}
