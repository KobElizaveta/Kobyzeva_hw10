namespace Latypova_hw10.task2
{
    public class People
    {
        public string Name { get; set; }
        public List<Hobby> Hobbies { get; set; }
        public List<string> Reaction { get; set; }
        private static List<string> _reactionDefault = new List<string>() { "Урааа", "Вау", "Покупаю билеты", "Обязательно пойду", "Так долго этого ждал(-а)!)" };
        private static List<Hobby> _hobbyDefault = new List<Hobby>() { new Hobby("Кино"), new Hobby("Компьютрные игры"), new Hobby("Прогулка") };

        public People(string name, List<Hobby> hobbies, List<string> reaction)
        {
            Name = name;
            Hobbies = hobbies;
            Reaction = reaction;
        }

        public People(string name, List<Hobby> hobbies)
        {
            Name = name;
            Hobbies = hobbies;
            Reaction = _reactionDefault;
        }
        public People(string name, List<string> reaction)
        {
            Name = name;
            Hobbies = _hobbyDefault;
            Reaction = reaction;
        }

        public People(string name)
        {
            Name = name;
            Hobbies = _hobbyDefault;
            Reaction = _reactionDefault;
        }
    }
}
