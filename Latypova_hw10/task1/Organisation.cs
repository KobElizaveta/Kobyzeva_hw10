
using System.Globalization;

namespace Latypova_hw10.task1
{
    public class Organisation
    {
        internal static string PathEvents  = @"..\..\..\task1\File\FileEvents.txt";
        internal static string PathParticipants = @"..\..\..\task1\File\FileStudents.txt"; //формат: "ИН; Имя; Группа; Рейтинг"
        internal List<Participant> Participants = new List<Participant>();

        public Organisation()
        {
            if (!File.Exists(PathEvents))
            {
                File.Create(PathEvents);
            }
            ReadFileParticipants();
        }

        private void ReadFileParticipants()
        {
            foreach(string line in File.ReadLines(PathParticipants))
            {
                string[] parametrs = line.Split("; ");
                if (parametrs.Length != 4 && parametrs.Length != 3)
                {
                    continue;
                }

                Guid.TryParse(parametrs[0], out Guid id);
                string name = parametrs[1];
                string group = parametrs[2];
                if (parametrs.Length == 4) 
                { 
                    float.TryParse(parametrs[3], out float rating);
                    var participant = new Participant(id, name, group, rating);
                    Participants.Add(participant);
                }
                else 
                { 
                    var participant = new Participant(id, name, group);
                    Participants.Add(participant);
                }  
            }
        }
        public void ChoiceParticipants()
        {
            var groups = new HashSet<string>();
            foreach(Participant patrisipant in Participants)
            {
                groups.Add(patrisipant.Group);
                if (groups.Count > 1) { break; }
            }

            var lines = File.ReadAllLines(PathEvents);
            var result = new List<string>(lines.Count());
            foreach(string line in lines)
            {
                var finalParticipant = new List<Guid>();
                string[] parametrs = line.Split("; ");

                if(parametrs.Length < 4) 
                {
                    result.Add(string.Join("; ", parametrs));
                    continue; 
                }

                string name = parametrs[0];
                DateOnly.TryParse(parametrs[1], out DateOnly date);
                uint.TryParse(parametrs[2], out uint countParticipant);
                uint.TryParse(parametrs[3], out uint countWishParticipant);
                var activity = AddEvent.ReadEvent(name, date, countParticipant, countWishParticipant);

                List<Participant> participantNotWish = new List<Participant>();
                if (countWishParticipant != (uint)0)
                {
                    List<Participant> participantWish = new List<Participant>();
                    foreach (var participant in Participants)
                    {
                        bool isWish = participant.AccountingWish(activity);
                        if (isWish) { participantWish.Add(participant); }
                        else { participantNotWish.Add(participant); }
                    }

                    var sortedParticipants = participantWish.OrderBy(x => x.Rating).ToList();
                    for (int i = 0; i < countWishParticipant && i < sortedParticipants.Count; i++)
                    {
                        finalParticipant.Add(sortedParticipants[i].Id);
                    }
                }
                else { participantNotWish = Participants; }

                var sortedParticipant = participantNotWish.OrderBy(x => x.Rating).ToList();
                for (int i = 0; i < countParticipant && i < sortedParticipant.Count; i++)
                {
                    finalParticipant.Add(sortedParticipant[i].Id);
                }

                result.Add($"{string.Join("; ", parametrs.Take(4))} {string.Join(", ", finalParticipant)}");
            }
            File.WriteAllLines(PathEvents, result);
            UpdateRating();
        }

        public void UpdateRating()
        {
            foreach(var participant in Participants)
            {
                participant.Rating = (float)0.0;
            }

            var lines = File.ReadAllLines(PathEvents).TakeLast(3);
            for(byte i = 0; i < lines.Count(); i++)
            {
                string[] parametrs = lines.ElementAt(i).Split("; ");
                if(parametrs.Length < 5) { continue; }
                byte firstIdParticipant = 4;
                for(int j = firstIdParticipant; j < parametrs.Count(); j++)
                {
                    string[] ids = parametrs[j].Split(", ");
                    foreach(string idStr in ids)
                    {
                        if (Guid.TryParse(idStr, out var id))
                        {
                            var part = Participants.FirstOrDefault(x => x.Id == id);
                            if (part != null)
                            {
                                part.Rating += (float)0.3;
                            }
                        }
                    }
                }
            }

            var updatedStudent = new List<string>();
            foreach(var participant in Participants)
            {
                updatedStudent.Add($"{participant.Id}; {participant.Name}; {participant.Group}; {participant.Rating}");
            }
            File.WriteAllLines(PathParticipants, updatedStudent);
        }
    }
}
