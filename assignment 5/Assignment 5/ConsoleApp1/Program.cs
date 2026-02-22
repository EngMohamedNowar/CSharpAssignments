namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //// part 1
            // Console.Write("Enter day:");
            // bool input = int.TryParse(Console.ReadLine(), out int number);
            // if (number >= 1 && number <= 7)
            // {
            //     DayOfWeek day = (DayOfWeek)number;
            //     Console.WriteLine($"Day is {day}");
            //     switch (day)
            //     {
            //         case DayOfWeek.Saturday:
            //         case DayOfWeek.Friday:
            //             Console.WriteLine("weekend");
            //             break;
            //         case DayOfWeek.Sunday:
            //         case DayOfWeek.Monday:
            //         case DayOfWeek.Tuesday:
            //         case DayOfWeek.Wednesday:
            //         case DayOfWeek.Thursday:
            //             Console.WriteLine("workday");
            //             break;

            //     }
            // }

            // Part 2
            //Console.Write("enter size: ");
            //bool option = int.TryParse(Console.ReadLine(), out int size);

            //double[] numbers = new double[size];
            //double sum = 0;
            //double avg = 0;
            //double max = numbers[0];
            //double min = numbers[0];

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.Write($"enter element [{i}]: ");
            //    double element = double.Parse(Console.ReadLine());
            //    numbers[i] = element;
            //    sum += numbers[i];

            //    if (numbers[i] > max)
            //        max = numbers[i];

            //    if (numbers[i] < min)
            //        min = numbers[i];
            //}
            //Console.WriteLine("Reversed array:");
            //for (int i = numbers.Length - 1; i >=0; i--)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            //avg = sum / numbers.Length;
            //Console.WriteLine("sum of array: " + sum);
            //Console.WriteLine("average of array: " + avg);
            //Console.WriteLine($"Max     = {max}");
            //Console.WriteLine($"Min     = {min}");

            #endregion
            #region Question 02

            //        int[,] grades = new int[3, 4];
            //        int totalSum = 0;

            //        for (int i = 0; i < 3; i++)
            //        {
            //            Console.WriteLine($"\nEnter grades for student {i + 1}:");

            //            for (int j = 0; j < 4; j++)
            //            {
            //                Console.Write($"Subject {j + 1}: ");
            //                grades[i, j] = int.Parse(Console.ReadLine());
            //            }
            //        }
            //        for (int i = 0; i < 3; i++)
            //        {
            //            int studentSum = 0;
            //            Console.Write($"student {i + 1}");

            //            for (int j = 0; j < 4; j++)
            //            {
            //                studentSum += grades[i,j];
            //            }
            //            totalSum += studentSum;
            //            double studentAverage = (double)studentSum / 4;
            //            Console.WriteLine("\nStudent Averages:" + studentAverage);
            //        }



            //        double totalAverage = (double)totalSum / 3 * 4;
            //        Console.WriteLine("total average of all classes:" + totalAverage);
            #endregion
            #region Question 03
            //int attempt = 5;

            //do
            //{
            //    Console.Write("Enter password: ");
            //    string password = Console.ReadLine();

            //    bool isDigit = false;
            //    bool isUpper = false;
            //    bool isWhite = false;

            //    if (password.Length >= 8)
            //    {
            //        foreach (char c in password)
            //        {
            //            if (char.IsDigit(c))
            //                isDigit = true;

            //            if (char.IsUpper(c))
            //                isUpper = true;

            //            if (char.IsWhiteSpace(c))
            //                isWhite = true;
            //        }

            //        if (isDigit && isUpper && !isWhite)
            //        {
            //            Console.WriteLine("Accepted Password");
            //            break;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid Password");
            //            Console.WriteLine("enter password with at least 8 character and at least one uppercase and add numbers and don't add white spaces");
            //            attempt--;
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Password too short");
            //        attempt--;
            //    }

            //} while (attempt > 0);
            #endregion
        }
    }


    }



