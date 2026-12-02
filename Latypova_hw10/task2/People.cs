namespace Latypova_hw10.task2
{
    public class People
    {
        public string Name { get; set; }
        public List<string> Hobbies { get; set; }
        public string Reaction { get; set; }
        private static string _reactionDefault = "Урааа";
        private static List<string> _hobbyDefault = new List<string>() { "Сериалы/фильмы", "Компьютрные игры", "Театр" };

        public People(string name, List<string> hobbies, string reaction)
        {
            Name = name;
            Hobbies = hobbies;
            Reaction = reaction;
        }

        public People(string name, List<string> hobbies)
        {
            Name = name;
            Hobbies = hobbies;
            Reaction = _reactionDefault;
        }

        public People(string name)
        {
            Name = name;
            Hobbies = _hobbyDefault;
            Reaction = _reactionDefault;
        }
    }
}
