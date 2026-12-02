
namespace Latypova_hw10.task1
{
    public class Activity
    {
        public static List<Dictionary<string, string>> Participants { get; set; }
        public DateOnly Date { get; set; }
        public string Name { get; set; }
        public uint CountParticipant { get; set; }
        public uint CountWishParticipant { get; set; }
        public List<Participant> ListParticipant = new List<Participant>();

        public Activity(string name, DateOnly date, uint countParticipant, uint countWishParticipant)
        {
            Date = date;
            Name = name;
            CountParticipant = countParticipant;
            CountWishParticipant = countWishParticipant;
        }
    }
}
