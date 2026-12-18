using EventFlow.Models;
using EventFlow.Queries;

namespace EventFlow;

class Program
{
    static void Main(string[] args)
    {
        List<Event> sampleEvents =
        [
            new(1, "Kodkväll i C#", "Bygga konsolappar tillsammans.", new DateTime(2027, 3, 10, 18, 0, 0), "Teknik", "Kodklubben", "Stadsbiblioteket"),
            new(2, "Vårmarknad i hamnen", "Hantverk, musik och fika.", new DateTime(2027, 4, 4, 11, 0, 0), "Kultur", "Hamnföreningen", "Inre hamnen"),
            new(3, ".NET & LINQ Workshop", "Praktisk kodning med samlingar.", new DateTime(2026, 11, 16, 17, 30, 0), "Teknik", "DevGuild", "Teknikhuset"),
            new(4, ".NET & LINQ Workshop 2", "fördjupande Praktisk kodning med samlingar.", new DateTime(2027, 2, 20, 17, 30, 0), "Teknik", "DevGuild", "Teknikhuset")
        ];

        var upcomingTeknik = EventQueries.GetUpcomingEvents(
            sampleEvents,
            currentTime: new DateTime(2027, 1, 1, 9, 0, 0),
            category: "teknik");

        if (upcomingTeknik.Count == 0)
        {
            Console.WriteLine("Inga kommande evenemang hittades för vald kategori.");
        }
        else
        {
            foreach (var ev in upcomingTeknik)
            {
                Console.WriteLine($"{ev.StartTime:yyyy-MM-dd HH:mm} | {ev.Title} ({ev.Category})");
            }
        }
    }
}
