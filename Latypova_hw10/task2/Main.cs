namespace Latypova_hw10.task2
{
    public class Main
    {
        public List<People> Peoples;
        public static Dictionary<string, List<string>> MassHobbies = new Dictionary<string, List<string>>()
        {
            {"Компьютрные игры", ["Выход новой игры", "Обновление игры"] },
            {"Сериалы/фильмы", ["Выход сериала", "Выход фильма"] },
            {"Музыка", ["Концерт", "Выход песни"] },
            {"Театр", ["Выход премьеры спектакля"] },
            {"Музеи", ["Обновление экспозиции"] },
            {"Рисование", ["Мастер-класс по рисованию"] },
            {"Рукоделие", ["Мастер-класс по вязанию"] }
        };

        public Main()
        {
            Peoples = new List<People>
                {
                new People("Марина"),
                new People("Василиса", new List<string>() { "Музеи", "Сериалы/фильмы" }),
                new People("Евдокия", new List<string>() { "Музыка", "Театр", "Рукоделие" }, "Я в восторге")
                };
        }
        public void NewActivity(string newActivity)
        {
            string hobbyActivity = null;
            foreach(var item in MassHobbies)
            {
                foreach(string activity in item.Value)
                {
                    if (activity.Trim() == newActivity.Trim())
                    {
                        hobbyActivity = item.Key;
                        break;
                    }
                }
                if (hobbyActivity != null) { break; }
            }
            if (hobbyActivity is null) 
            {
                Console.WriteLine("Хобби не нашлось к данному событию(");
                return;
            }

            bool isFindPeople = false;
            foreach (var people in Peoples)
            {
                foreach (var item in people.Hobbies)
                {
                    if (item == hobbyActivity)
                    {
                        Console.WriteLine($"{people.Name} заинтересовалась. Её реакция: {people.Reaction}");
                        isFindPeople = true;
                    }
                }
            }
            if(!isFindPeople)
            {
                Console.WriteLine("Никто не заинтересовался");
            }
        }

        public void PrintEvents()
        {
            Console.WriteLine("Всевозможные события: ");
            foreach(var hobby in MassHobbies)
            {
                foreach(var activity in hobby.Value)
                {
                    Console.WriteLine(activity.ToString());
                }
            }
        }

        public void PrintPeoples()
        {
            Console.WriteLine("Людишки:");
            foreach(var people in Peoples)
            {
                Console.WriteLine($"Имя: {people.Name}; хобби: {string.Join(", ", people.Hobbies)}; реакция: {people.Reaction}");
            }
        }
    }
}
