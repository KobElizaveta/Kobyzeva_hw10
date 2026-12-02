
namespace Tumakov.Build
{
    public class Building
    {
        private static int _number0 = 0;
        private int _number;
        private float _high;
        private byte _floors;
        private int _apartaments;
        private byte _entrances;
        private Guid _id;

        public Guid Id
        {
            get { return _id; }
        }
        public float High
        {
            get { return _high; }
            set { _high = value; }
        }
        public byte Floors
        {
            get { return _floors; }
            set { _floors = value; }
        }
        public int Apartaments
        {
            get { return _apartaments; }
            set { _apartaments = value; }
        }
        public byte Entrances
        {
            get { return _entrances; }
            set { _entrances = value; }
        }

        internal Building(Guid id, float high, byte floors, int apartaments, byte entrances)
        {
            _number0++;
            _id = id;
            _number = _number0;
            High = high;
            Floors = floors;
            Apartaments = apartaments;
            Entrances = entrances;
        }

        public void PrintOnConsole()
        {
            Console.WriteLine($"Уникальный номер: {_number}, высота: {High}, этажность: {Floors}, количество квартир: {Apartaments}, подъездов: {Entrances}");
        }

        public int FLoorHeight()
        {
            return (int)Math.Round(High*1.0 / Floors);
        }

        public int AppartamentsPerEntrance()
        {
            return (int)Math.Round(Apartaments*1.0 / Entrances);
        }

        public int ApartamentsPerFloor()
        {
            return (int)Math.Round(Apartaments*1.0 / Floors);
        }

        public int AppartamentsPerLanding()
        {
            return (int)Math.Round(Apartaments*1.0 / Floors / Entrances);
        }

        public override string ToString()
        {
            return $"Id: {Id}; Высота: {High}; Этажи: {Floors}; Квартиры: {Apartaments}; Подъезды: {Entrances}";
        }
    }
}
