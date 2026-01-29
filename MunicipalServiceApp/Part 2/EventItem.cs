using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{


    public class EventItem
    {
        public string Title { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public int Priority { get; set; }

        SortedDictionary<DateTime, List<EventItem>> eventsByDate =
    new SortedDictionary<DateTime, List<EventItem>>();

        Dictionary<string, List<EventItem>> eventsByCategory =
    new Dictionary<string, List<EventItem>>();

        HashSet<string> categories = new HashSet<string>();

        Queue<EventItem> upcomingEvents = new Queue<EventItem>();


        private void LoadEvents()
        {
            AddEvent(new EventItem
            {
                Title = "Community Clean-Up",
                Category = "Environment",
                Date = DateTime.Today.AddDays(2),
                Priority = 1
            });

            AddEvent(new EventItem
            {
                Title = "Water Maintenance Notice",
                Category = "Utilities",
                Date = DateTime.Today.AddDays(1),
                Priority = 0
            });
        }
        private void AddEvent(EventItem ev)
        {
            if (!eventsByDate.ContainsKey(ev.Date))
                eventsByDate[ev.Date] = new List<EventItem>();

            eventsByDate[ev.Date].Add(ev);

            if (!eventsByCategory.ContainsKey(ev.Category))
                eventsByCategory[ev.Category] = new List<EventItem>();

            eventsByCategory[ev.Category].Add(ev);

            categories.Add(ev.Category);
            upcomingEvents.Enqueue(ev);
            
        }



    }




}
