
namespace Latypova_hw10.task1
{
    public class Participant
    {
        public Guid Id {  get; }
        public string Name { get; }
        public string Group { get; }
        public float Rating { get; set; }
        private Random _random = new Random();

        public Participant(string name, string group)
        {
            Id = Guid.NewGuid();
            Name = name;
            Group = group;
            Rating = 0;
        }
        public Participant(string name, string group, float rating)
        {
            Id = Guid.NewGuid();
            Name = name;
            Group = group;
            Rating = 0;
        }
        public Participant(Guid id, string name, string group)
        {
            Id = id;
            Name = name;
            Group = group;
            Rating = 0;
        }
        public Participant(Guid id, string name, string group, float rating)
        {
            Id = id;
            Name = name;
            Group = group;
            Rating = 0;
        }

        public bool AccountingWish(Activity activity)
        {
            int wish = _random.Next(0, 10);
            if (wish % 2 == 1) { return false; }
            else { return true; }
        }
    }
}
