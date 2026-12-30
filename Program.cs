using System;

public class Training
{
    // Properties
    public int Fan { get; set; }
    public int Light { get; set; }
    public int Desk { get; set; }

    // Method
    public void Display()
    {
        Console.WriteLine("Fans: " + Fan);
        Console.WriteLine("Lights: " + Light);
        Console.WriteLine("Desks: " + Desk);
    }
}

// Child Class
public class Classroom : Training
{
    public int Projector { get; set; }

    public void AddProjector()
    {
        Projector += 1;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Creating object
        Classroom room = new Classroom();

        // Initial quantities
        room.Fan = 2;
        room.Light = 5;
        room.Desk = 5;
        room.Projector = 1;

        // Calling methods
        room.Display();
        room.AddProjector();

        // Displaying updated quantity
        Console.WriteLine("Projectors: " + room.Projector);
    }
}
