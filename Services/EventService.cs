using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class EventService
    {
        private List<EventModel> events = new()
        {
            new EventModel { Id = 1, Name = "Tech Conference", Date = new DateTime(2025, 5, 20), Location = "Beograd" },
            new EventModel { Id = 2, Name = "HR Summit", Date = new DateTime(2025, 6, 10), Location = "Novi Sad" },
            new EventModel { Id = 3, Name = "Marketing Meetup", Date = new DateTime(2025, 7, 15), Location = "Niš" }
        };

        public List<EventModel> GetEvents() => events;

        public EventModel? GetEventById(int id) =>
            events.FirstOrDefault(e => e.Id == id);

        public void AddEvent(EventModel newEvent)
        {
            newEvent.Id = events.Max(e => e.Id) + 1;
            events.Add(newEvent);
        }

        public void RegisterForEvent(int id)
        {
            var ev = events.FirstOrDefault(e => e.Id == id);
            if (ev != null)
            {
                ev.IsRegistered = true;
            }
        }

    }
}
