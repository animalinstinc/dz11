using System;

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

class Program
{
    static void Main()
    {
        Building b1 = new Building();
        b1.Height = 45;
        b1.Floors = 15;
        b1.Flats = 180;
        b1.Entrances = 3;

        Building b2 = new Building();
        b2.Height = 27.5;
        b2.Floors = 9;
        b2.Flats = 72;
        b2.Entrances = 2;

        b1.Print();
        b2.Print();

        Console.WriteLine("Номер b1: " + b1.Num);
        Console.WriteLine("Высота b2: " + b2.Height);
        Console.WriteLine("Этажей в b1: " + b1.Floors);
    }
}