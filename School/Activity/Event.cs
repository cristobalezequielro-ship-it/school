using System;

namespace School.Activity
{
    public class Event
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public int ExpectedAttendees { get; set; }

        public Event(string title, DateTime date, string location, int expectedAttendees)
        {
            this.Title = title;
            this.Date = date;
            this.Location = location;
            this.ExpectedAttendees = expectedAttendees;
        }

        public void Announce()
        {
            Console.WriteLine($"ANUNCIO: El evento '{this.Title}' se llevará a cabo el {this.Date.ToShortDateString()} en {this.Location}.");
        }
    }
}