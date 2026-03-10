namespace fesztival_tracker.Models
{
    public class Fesztival
    {
        public string Name { get; set; }

        public string Location { get; set; }

        public DateTime Date { get; set; }

        public Fesztival() { }

        public Fesztival(string name, string location, string date)
        {
            Name = name;
            Location = location;
            Date = DateTime.Parse(date);
        }
    }
}
