#region Main Program
using System.Net.Sockets;

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();

        #region Input Tickets
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\nEnter data for Ticket {i + 1}");

            Console.Write("Movie Name: ");
            string movie = Console.ReadLine();

            Console.Write("Ticket Type (0=Standard,1=VIP,2=IMAX): ");
            TicketType type = (TicketType)int.Parse(Console.ReadLine());

            Console.Write("Seat Row: ");
            char row = char.Parse(Console.ReadLine());

            Console.Write("Seat Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Price: ");
            double price = double.Parse(Console.ReadLine());

            SeatLocation seat = new SeatLocation(row, number);

            Ticket ticket = new Ticket(movie, type, seat, price);

            cinema.AddTicket(ticket);
        }
        #endregion


        #region Print Tickets
        Console.WriteLine("\n========== All Tickets ==========");

        for (int i = 0; i < 3; i++)
        {
            var t = cinema[i];

            Console.WriteLine(
                $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat {t.Seat} | Price {t.Price} | After Tax {t.PriceAfterTax}"
            );
        }
        #endregion


        #region Search Movie
        Console.WriteLine("\n========== Search ==========");
        Console.Write("Enter movie name: ");

        string search = Console.ReadLine();

        var found = cinema.GetMovie(search);

        if (found != null)
            Console.WriteLine($"Found: Ticket #{found.TicketId} | {found.MovieName}");
        else
            Console.WriteLine("Movie not found");
        #endregion


        #region Statistics
        Console.WriteLine($"\nTotal Tickets Sold: {Ticket.GetTotalTicketsSold()}");

        Console.WriteLine($"Booking Reference 1: {BookingHelper.GenerateBookingReference()}");
        Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

        double discount = BookingHelper.CalcGroupDiscount(5, 80);

        Console.WriteLine($"Group Discount (5 x 80): {discount}");
        #endregion
    }
}
#endregion