namespace Simple_Menu_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your menu chioce");
            int MenuChoice = Convert.ToInt32(Console.ReadLine());
            switch (MenuChoice)
            {
                    case 1:
                    Console.WriteLine("Add Item");
                    break;
                    case 2:
                    Console.WriteLine("Delete Item");
                    break;
                    case 3:
                    Console.WriteLine("Update Item");
                    break;
                    case 4:
                    Console.WriteLine("Exit");
                    break;
                    default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}
