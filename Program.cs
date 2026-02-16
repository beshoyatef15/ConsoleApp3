using System;


///////////////////////  Part 01  //////////////////////////


public class Person
{
    public string Name;
}

public struct Point
{
    public int X;
}

public class Student
{
    public string Name;
    private int age;

    public void SetAge(int a)
    {
        age = a;
    }

    public int GetAge()
    {
        return age;
    }
}

namespace MyLibrary
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }
    }
}


//////////////// Movie Ticket Booking System ///////////////


public enum TicketType
{
    Standard = 0,
    VIP = 1,
    IMAX = 2
}

public struct SeatLocation
{
    public char Row;
    public int Number;

    public SeatLocation(char row, int number)
    {
        Row = row;
        Number = number;
    }

    public override string ToString()
    {
        return $"{Row}{Number}";
    }
}

public class Ticket
{
    public string MovieName;
    public TicketType Type;
    public SeatLocation Seat;
    private double Price;

    private void Initialize(string movieName, TicketType type, SeatLocation seat, double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
    {
        Initialize(movieName, type, seat, price);
    }

    public Ticket(string movieName)
    {
        Initialize(movieName, TicketType.Standard, new SeatLocation('A', 1), 50);
    }

    public double CalcTotal(double taxPercent)
    {
        return Price + (Price * taxPercent / 100.0);
    }

    public void ApplyDiscount(ref double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
            discountAmount = 0;
        }
    }

    public double GetPrice()
    {
        return Price;
    }

    public void PrintTicket(double taxPercent)
    {
        Console.WriteLine("Movie    : " + MovieName);
        Console.WriteLine("Type     : " + Type);
        Console.WriteLine("Seat     : " + Seat);
        Console.WriteLine("Price    : " + Price.ToString("F2"));
        Console.WriteLine("Total (" + taxPercent + "% tax) : " + CalcTotal(taxPercent).ToString("F2"));
    }
}


/////////////////////////// Main ///////////////////////////


class Program
{
    static void Main()
    {
        RunPart01();
        Console.WriteLine("\n============================\n");
        RunMovieSystem();
    }

    static void RunPart01()
    {
        Console.WriteLine("===== Part 01 Output =====");

        Person p1 = new Person();
        p1.Name = "Ahmed";
        Person p2 = p1;
        p2.Name = "Ali";
        Console.WriteLine("Person Name: " + p1.Name);

        Point pt1;
        pt1.X = 10;
        Point pt2 = pt1;
        pt2.X = 20;
        Console.WriteLine("Point X: " + pt1.X);

        Student s = new Student();
        s.Name = "Sara";
        s.SetAge(22);
        Console.WriteLine("Student Name: " + s.Name);
        Console.WriteLine("Student Age: " + s.GetAge());

        MyLibrary.Calculator calc = new MyLibrary.Calculator();
        Console.WriteLine("5 + 3 = " + calc.Add(5, 3));
        Console.WriteLine("10 - 4 = " + calc.Subtract(10, 4));
    }

    static void RunMovieSystem()
    {
        Console.Write("Enter Movie Name: ");
        string movieName = Console.ReadLine();

        Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
        int typeInput = int.Parse(Console.ReadLine());
        TicketType type = (TicketType)typeInput;

        Console.Write("Enter Seat Row (A, B, C...): ");
        char row = char.Parse(Console.ReadLine());

        Console.Write("Enter Seat Number: ");
        int number = int.Parse(Console.ReadLine());

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter Discount Amount: ");
        double discount = double.Parse(Console.ReadLine());

        SeatLocation seat = new SeatLocation(row, number);
        Ticket ticket = new Ticket(movieName, type, seat, price);

        Console.WriteLine();
        Console.WriteLine("===== Ticket Info =====");
        ticket.PrintTicket(14);

        Console.WriteLine();
        Console.WriteLine("===== After Discount =====");
        Console.WriteLine("Discount Before : " + discount.ToString("F2"));

        ticket.ApplyDiscount(ref discount);

        Console.WriteLine("Discount After  : " + discount.ToString("F2"));
        Console.WriteLine("Movie    : " + ticket.MovieName);
        Console.WriteLine("Type     : " + ticket.Type);
        Console.WriteLine("Seat     : " + ticket.Seat);
        Console.WriteLine("Price    : " + ticket.GetPrice().ToString("F2"));
        Console.WriteLine("Total (14% tax) : " + ticket.CalcTotal(14).ToString("F2"));
    }
}
