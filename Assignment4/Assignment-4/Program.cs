using System.Diagnostics;
using System.Text;

namespace Assignment_4
{
    internal class Program
    {
        static int attempt = 5;
        static void Main(string[] args)
        {
            #region Question 01 
            //// (a): because string is immutable and creates new object every iteration .

            ////(b):
            //Stopwatch sw1 = new Stopwatch();
            //sw1.Start();
            //StringBuilder sb = new StringBuilder();
            //for(int i=0; i <= 5000; i++)
            //{
            //    sb.Append("PROD" + i + ",");
            //    //Console.Write(sb[i]);
            //}
            //sw1.Stop();


            //Stopwatch sw2 = new Stopwatch();
            //sw1.Start();
            //string time = "";
            //for (int i = 0; i <= 5000; i++)
            //{
            //    time += "PROD" + i+",";
            //    //Console.Write(sb[i]);
            //}
            ////(c): 
            //Console.WriteLine("string builder: " + sw1.ElapsedMilliseconds);
            //Console.WriteLine("string: " + sw2.ElapsedMilliseconds);
            #endregion
            #region Question 02

            //Console.Write("Enter your age: ");

            //if (!int.TryParse(Console.ReadLine(), out int age))
            //{
            //    Console.WriteLine("Invalid age input");
            //    return;
            //}

            //Console.Write("Day: ");
            //string day = Console.ReadLine().ToLower();

            //Console.WriteLine("studentId: (yes|no) ");
            //string option = Console.ReadLine();

            //double price = 0;
            //if (age < 5)
            //{
            //    Console.WriteLine("Your ticket is free");
            //    return;
            //}
            //else if (age <= 12)
            //{
            //    price = 30;
            //}
            //else if (age <= 59)
            //{
            //    price = 50;
            //}
            //else
            //{
            //    price = 25;
            //}

            //double weekend = 0;
            //if (day == "friday" || day == "saturday")
            //{
            //    weekend = 10;
            //}

            //double subtotal = price + weekend;

            //double discount = 0;
            //if (option == "yes")
            //{
            //    discount =subtotal*0.30;
            //}
            //double finalPrice = subtotal - discount;
            //Console.WriteLine("\n--- Ticket Breakdown ---");
            //Console.WriteLine("Base price: " + price);
            //Console.WriteLine("Weekend extra: " + weekend);
            //Console.WriteLine("Subtotal: " + subtotal);
            //Console.WriteLine("Student discount (30%): -" + discount);
            //Console.WriteLine("Final price: " + finalPrice);

            #endregion
            #region Question 03
            // (a): 
            //string fileExtension = ".pdf";
            //string fileType;
            //switch (fileExtension)
            //{
            //    case ".pdf":
            //        fileType = "pdfDocument";
            //       break;
            //    case ".docx":
            //    case ".doc":
            //        fileType = "word document";
            //        break;
            //    case ".xlsx":
            //    case ".xls":
            //        fileType = "Excel Spreadsheet";
            //        break;
            //    case ".jpg":
            //    case ".png":
            //    case ".gif":
            //        fileType = "image file ";
            //        break;
            //    default:
            //        fileType = "unkown file type ";
            //        break;
            //}

            //(b)
            //string fileExtension = ".pdf";

            //string fileType = fileExtension.ToLower() switch
            //{
            //    ".pdf" => "PDF Document",
            //    ".doc" or ".docx" => "Word Document",
            //    ".xls" or ".xlsx" => "Excel Spreadsheet",
            //    ".jpg" or ".png" or ".gif" => "Image File",
            //    _ => "Unknown File Type"
            //};


            #endregion
            #region Question 04
            //(a)
            //int temperature = 35;
            //string weatherAdvice;

            //weatherAdvice = temperature < 0 ? "freezing stay indoors" : temperature < 15 ? "cold wear a jacket":temperature<25?"pleasent weather": temperature < 35?"warm stay hydrated":"hot avoid sun exposure";

            //(b)  Is the ternary version more readable? When would you 
            //choose one over the other ? its readable when condition is simple else is non readable , chose it in simple logic 
            #endregion
            #region Question 05
            //int attempt = 5;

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
            #region Question 06
            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
            double sum = 0;
            int count = 0;
            int excellent = 0;
            int veryGood = 0;
            int good = 0;
            int fairPlus = 0;
            int fair = 0;

            for (int i = 0; i < scores.Length; i++)
            {

                //(a)
                if (scores[i] < 50)
                {
                    Console.WriteLine($"failing score: {scores[i]}");
                }

                //(c)
                if (scores[i] > 40)
                {
                    sum += scores[i];
                    count++;   
                }


                //(d)
                if (scores[i] >= 90 && scores[i] <= 100)
                {
                    excellent++;
                }
                else if (scores[i] >= 80 && scores[i] < 90 )
                {
                    veryGood++;
                }
                else if (scores[i] >= 70 && scores[i] < 80)
                {
                    good++;
                }
                else if (scores[i] >= 60 && scores[i] < 70)
                {
                    fairPlus++;
                }
                else if ( scores[i] < 60 && scores[i] >= 0)
                {
                    fair++;
                }


            }
            //(b)
            foreach (int num in scores)
            {

                if (num >= 90)
                {
                    Console.WriteLine($"first degree {num}");
                    break;
                }
            }

            Console.WriteLine("sum = " + sum);
            if (count > 0){Console.WriteLine($"average of scores above 40 is :{sum/count}");};
            Console.WriteLine($"number of student have excellent degree between 90 & 100 is :  {excellent}");
            Console.WriteLine($"number of student have very good degree between 80 & 89 is:  {veryGood}");
            Console.WriteLine($"number of student have good degree between 70 & 79 is:  {good}");
            Console.WriteLine($"number of student have fair plus degree between 60 & 69 is:  {fairPlus}");
            Console.WriteLine($"number of student have fair degree bellow 60 is:  {fair}");
            #endregion
        }

    }

}
