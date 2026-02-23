namespace StudentGradeManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[5];
            for(int i = 0; i < arr.Length; i++)
            {
                Console.Write($"student {i+1} score: ");
                bool option1 = int.TryParse(Console.ReadLine(), out int score);
                arr[i]= score;
            }
            for(int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"student {i + 1}: {arr[i]} Grade: {GetGrade(arr[i])}");
            }
            Console.WriteLine($"Average: {AverageScore(arr)}");
            MaxMinScore(arr, out int max, out int min);
            Console.WriteLine($"maximum score : {max}");
            Console.WriteLine($"minimum score : {min}");


            //GetGrade(arr);
        }
        public static GradeValues GetGrade(int num)
        {
            GradeValues grade;
                if (num >= 90)
                    return grade = GradeValues.A;
                else if (num >= 80)
                    return grade = GradeValues.B;
                else if (num >= 70)
                    return grade = GradeValues.C;
                else if (num >= 60)
                    return grade = GradeValues.D;
                else
                    return grade = GradeValues.F;
        }
        public static double AverageScore(int[] arr)
        {
            int sum = 0;
            foreach(int num in arr)
            {
                sum += num;
            }
            double average = (double)sum / arr.Length;
            return average;
        }
        public static void MaxMinScore(int[] arr,out int max,out int min)
        {
            min = arr[0];
            max = arr[0]; 
            for(int i = 0; i < arr.Length; i++)
            {
                if (min > arr[i])
                {
                    min = arr[i];
                }
                if (max < arr[i])
                {
                    max = arr[i];
                }
            }

        }
    }
}
