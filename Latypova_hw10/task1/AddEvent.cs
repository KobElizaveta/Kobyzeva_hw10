namespace Latypova_hw10.task1
{
    public class AddEvent
    {
        private static string _path = Organisation.PathEvents;
        public static Activity CreateEvent(string name, DateOnly date)
        {
            uint countParticipant = 5;
            uint countWishParticipant = 2;
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            Console.WriteLine($"{newEvent.Name} добавлено");
            AddInFile(newEvent);
            return newEvent;
        }
        public static Activity CreateEvent(string name, DateOnly date,  uint countParticipant)
        {
            uint countWishParticipant = (uint)Math.Round((decimal)countParticipant / 2);
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            Console.WriteLine($"{newEvent.Name} добавлено");
            AddInFile(newEvent);
            return newEvent;
        }
        public static Activity CreateEvent(string name, DateOnly date, uint countParticipant, uint countWishParticipant)
        {
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            Console.WriteLine($"{newEvent.Name} добавлено");
            AddInFile(newEvent);
            return newEvent;
        }

        public static Activity ReadEvent(string name, DateOnly date)
        {
            uint countParticipant = 5;
            uint countWishParticipant = 2;
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            return newEvent;
        }
        public static Activity ReadEvent(string name, DateOnly date, uint countParticipant)
        {
            uint countWishParticipant = (uint)Math.Round((decimal)countParticipant / 2);
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            return newEvent;
        }
        public static Activity ReadEvent(string name, DateOnly date, uint countParticipant, uint countWishParticipant)
        {
            var newEvent = new Activity(name, date, countParticipant, countWishParticipant);
            return newEvent;
        }

        public static void AddInFile(Activity activity)
        {
            if (!File.Exists(_path))
            {
                File.Create(_path).Close();
            }
            File.AppendAllText(_path, $"{activity.Name}; {activity.Date}; {activity.CountParticipant}; {activity.CountWishParticipant};" + Environment.NewLine);
        }
    }
}
