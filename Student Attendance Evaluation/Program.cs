namespace Student_Attendance_Evaluation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter days attendance");
            int DaysAttended = Convert.ToInt32(Console.ReadLine());
            if (DaysAttended >= 20)
            {
                Console.WriteLine("Excellent Attendance");
            }
            else if (DaysAttended >= 10)
            {
                Console.WriteLine("Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible");
            }



        }
    }
}
