using System;
namespace dz11
{

    class Building
    {
        private static int lastNum = 0;
        private int num;
        private double height;
        private int floors;
        private int flats;
        private int entrances;

        public Building()
        {
            num = NextNum();
        }

        private static int NextNum()
        {
            lastNum = lastNum + 1;
            return lastNum;
        }

        public int Num
        {
            get { return num; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public int Floors
        {
            get { return floors; }
            set { floors = value; }
        }

        public int Flats
        {
            get { return flats; }
            set { flats = value; }
        }

        public int Entrances
        {
            get { return entrances; }
            set { entrances = value; }
        }

        public double FloorHeight()
        {
            if (floors == 0)
            {
                return 0;
            }
            return height / floors;
        }

        public int FlatsInEntrance()
        {
            if (entrances == 0)
            {
                return 0;
            }
            return flats / entrances;
        }

        public int FlatsOnFloor()
        {
            if (floors == 0)
            {
                return 0;
            }
            return flats / floors;
        }

        public int FlatsOnFloorInEntrance()
        {
            if (floors == 0 || entrances == 0)
            {
                return 0;
            }
            return flats / (floors * entrances);
        }

        public void Print()
        {
            Console.WriteLine("Здание №" + num);
            Console.WriteLine("Высота: " + height);
            Console.WriteLine("Этажей: " + floors);
            Console.WriteLine("Квартир: " + flats);
            Console.WriteLine("Подъездов: " + entrances);
            Console.WriteLine("Высота этажа: " + FloorHeight());
            Console.WriteLine("Квартир в подъезде: " + FlatsInEntrance());
            Console.WriteLine("Квартир на этаже: " + FlatsOnFloor());
            Console.WriteLine("Квартир на этаже в подъезде: " + FlatsOnFloorInEntrance());
            Console.WriteLine();
        }
    }

    class Buildings
    {
        private Building[] arr = new Building[10];

        public Buildings()
        {
            for (int i = 0; i < 10; i++)
            {
                arr[i] = new Building();
            }
        }
        public Building this[int number]
        {
            get
            {
                if (number < 1 || number > 10)
                {
                    return null;
                }
                return arr[number - 1];
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Buildings building = new Buildings();

            building[1].Height = 45;
            building[1].Floors = 15;
            building[1].Flats = 180;
            building[1].Entrances = 3;

            building[2].Height = 27.5;
            building[2].Floors = 9;
            building[2].Flats = 72;
            building[2].Entrances = 2;

            building[1].Print();
            building[2].Print();

            // Несуществующий номер
            if (building[11] == null)
            {
                Console.WriteLine("Здания с номером 11 нет");
            }
        }
    }
}