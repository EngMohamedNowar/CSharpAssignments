namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //Console.Write("num 1: ");
            //bool option1 = double.TryParse(Console.ReadLine(), out double num1);
            //if (!option1)
            //{
            //    Console.WriteLine("Invalid input for the First number.");
            //    return;
            //}
            //Console.Write("num 2: ");
            //bool option2 = double.TryParse(Console.ReadLine(), out double num2);
            //if ( num2 == 0)
            //{
            //    Console.WriteLine("Invalid input for the Second number.");
            //    return;
            //}
            //Console.Write("operator: ");
            //char Operator = char.Parse(Console.ReadLine());
            //try
            //{
            //    switch (Operator)
            //    {
            //        case '+':    
            //            Console.WriteLine($"result = {Addition(num1, num2)} ");
            //            break;
            //        case '-':
            //            Console.WriteLine($"result = {Subtract(num1, num2)} ");
            //            break;
            //        case '*':
            //            Console.WriteLine($"result = {Multiply(num1, num2)} ");
            //            break;
            //        case '/':
            //            Console.WriteLine($"result = {Divide(num1, num2)} ");
            //            break;
            //    }

            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("can't divide by zero ");

            //}catch(Exception ex)
            //{
            //    Console.Write(ex.Data);
            //}
            #endregion
            #region Question 02
            //Console.Write("Enter radius: ");

            //if (!double.TryParse(Console.ReadLine(), out double radius) || radius < 0)
            //{
            //    Console.WriteLine("Invalid radius.");
            //    return;
            //}

            //CalculateCircle(radius, out double area, out double circumference);
            #endregion


        }
        //static void CalculateCircle(double radius, out double area, out double circumference)
        //{
        //    area = Math.PI * radius * radius;
        //    circumference = 2 * Math.PI * radius;
        //    Console.WriteLine($"Area = {area}");
        //    Console.WriteLine($"Circumference = {circumference}");
        //}


        //public static double Addition(double num1,double num2)
        //{
        //    return num1+num2;
        //}
        //public static double Subtract(double num1, double num2)
        //{
        //    return num1 - num2;
        //}
        //public static double Multiply(double num1, double num2)
        //{
        //    return num1 * num2;
        //}
        //public static double Divide(double num1, double num2)
        //{
        //    return num1 / num2;
        //}
    }
}
