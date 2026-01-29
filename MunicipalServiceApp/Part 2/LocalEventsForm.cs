using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServiceApp
{
    public partial class LocalEventsForm : Form
    {
        // DATA STRUCTURES
        private SortedDictionary<DateTime, List<EventItem>> eventsByDate =
            new SortedDictionary<DateTime, List<EventItem>>();

        private Dictionary<string, int> searchHistory =
            new Dictionary<string, int>();

        public LocalEventsForm()
        {
            InitializeComponent();
        }

        private void LocalEventsForm_Load(object sender, EventArgs e)
        {
            LoadEvents();

            cmdCategoryFilter.Items.Clear();
            cmdCategoryFilter.Items.AddRange(
                eventsByDate
                    .SelectMany(entry => entry.Value)
                    .Select(entry => entry.Category)
                    .Distinct()
                    .ToArray()
            );

            DisplayEvents(eventsByDate.SelectMany(entry => entry.Value));
        }

        // LOAD SAMPLE EVENTS
        private void LoadEvents()
        {
            AddEvent(new EventItem
            {
                Title = "Community Clean-Up",
                Category = "Environment",
                Date = DateTime.Today.AddDays(2)
            });

            AddEvent(new EventItem
            {
                Title = "Water Maintenance Notice",
                Category = "Utilities",
                Date = DateTime.Today.AddDays(1)
            });

            AddEvent(new EventItem
            {
                Title = "Road Repair Project",
                Category = "Infrastructure",
                Date = DateTime.Today.AddDays(3)
            });
        }

        private void AddEvent(EventItem ev)
        {
            DateTime key = ev.Date.Date;

            if (!eventsByDate.ContainsKey(key))
            {
                eventsByDate[key] = new List<EventItem>();
            }

            eventsByDate[key].Add(ev);
        }

        // DISPLAY EVENTS
        private void DisplayEvents(IEnumerable<EventItem> events)
        {
            lstEvents.Items.Clear();

            foreach (var ev in events)
            {
                lstEvents.Items.Add($"{ev.Date:d} - {ev.Title} ({ev.Category})");
            }
        }

        // SEARCH BUTTON
        private void btnSearch_Click(object sender, EventArgs e)
        {
            var results = eventsByDate
                .Where(entry => entry.Key == dtpDateFilter.Value.Date)
                .SelectMany(entry => entry.Value);

            if (cmdCategoryFilter.SelectedItem != null)
            {
                string category = cmdCategoryFilter.SelectedItem.ToString();
                results = results.Where(ev => ev.Category == category);
                TrackSearch(category);
            }

            if (!results.Any())
            {
                MessageBox.Show("No events found for the selected criteria.");
            }

            DisplayEvents(results);
        }

        // TRACK SEARCHES (FOR RECOMMENDATIONS)
        private void TrackSearch(string category)
        {
            if (!searchHistory.ContainsKey(category))
            {
                searchHistory[category] = 0;
            }

            searchHistory[category]++;
        }
    }

}
