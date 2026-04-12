using System;
using TicketingSystem.Enums;

namespace TicketingSystem.Models
public class Ticket
{
    private string _movieName;
    public string MovieName {
    get { return _movieName}; 
        set
        {
            if (_movieName == null)
            {

            }

        };
    }
    public TicketType Type { get; set; }
    public Seat Seat { get; set; }

    private double Price;

    // Full constructor
    public Ticket(string movieName, TicketType type, Seat seat, double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    // Constructor with default values
    public Ticket(string movieName)
        : this(movieName, TicketType.Standard, new Seat('A', 1), 50)
    {
    }

    public double CalcTotal(double taxPercent)
    {
        return Price + (Price * taxPercent / 100);
    }

    public void ApplyDiscount(double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
        }
    }

    public void PrintTicket()
    {
        Console.WriteLine("===== Ticket Info =====");
        Console.WriteLine($"Movie : {MovieName}");
        Console.WriteLine($"Type  : {Type}");
        Console.WriteLine($"Seat  : {Seat}");
        Console.WriteLine($"Price : {Price:F2}");
    }
}