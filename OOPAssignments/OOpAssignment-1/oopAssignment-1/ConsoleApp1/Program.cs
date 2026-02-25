//using TicketingSystem.Enums;
//using TicketingSystem.Models;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            /*
             * Class is a reference type. It is stored in the heap and passed by reference.
               Struct is a value type. It is stored in the stack and passed by value.
               When you copy a class object, both variables refer to the same memory location.
               When you copy a struct, a new separate copy is created.
             * */
            #endregion
            #region Question 02
            /*
             * Public members can be accessed from anywhere.
               Private members can only be accessed inside the same class.
               Private is mainly used for encapsulation and protecting data.
             */
            #endregion
            #region Question 03
            /*
             * Create a new Class Library project in Visual Studio.
               Add your classes and methods inside it.
               Build the project.
               Add a Project Reference to it in another project.

               Use its classes normally after adding using statement.
             */
            #endregion
            #region Question 04
            /*
             * A class library is a project that contains reusable classes and methods.

                We use it for:

                Code reusability

                Better project organization

                Separation of concerns

                Easier maintenance

                Reducing code duplication
             * */
            #endregion
            #region Question 05
            //Console.Write("Enter Movie Name: ");
            //string movie = Console.ReadLine();

            //Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
            //TicketType type = (TicketType)int.Parse(Console.ReadLine());

            //Console.Write("Enter Seat Row (A, B, C...): ");
            //char row = char.Parse(Console.ReadLine());

            //Console.Write("Enter Seat Number: ");
            //int number = int.Parse(Console.ReadLine());

            //Console.Write("Enter Price: ");
            //double price = double.Parse(Console.ReadLine());

            //Console.Write("Enter Discount Amount: ");
            //double discount = double.Parse(Console.ReadLine());

            //Seat seat = new Seat(row, number);
            //Ticket ticket = new Ticket(movie, type, seat, price);

            //double total = ticket.CalcTotal(14);

            //ticket.PrintTicket();
            //Console.WriteLine($"Total (14% tax): {total:F2}");

            //Console.WriteLine("===== After Discount =====");
            //ticket.ApplyDiscount(discount);
            //ticket.PrintTicket();

            #endregion
        }
    }
}
