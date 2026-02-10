namespace Smart_Parking_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter vechile type");
            int VehicleType = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter parking duration");
            int ParkingDuration = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter membership type");
            int MembershipType = Convert.ToInt32(Console.ReadLine());
            double PriceHour=1;
           
            switch (VehicleType)
            
            {
               
                case 1:
                                       
                    PriceHour = 10.0;
                    Console.WriteLine("Vechile type is:Car");
                    break;
                case 2:
                    PriceHour = 5.0;
                    Console.WriteLine("Vechile type is:Motorcycle");
                    break;
                case 3:
                    PriceHour = 20.0;
                    Console.WriteLine("Vechile type is:Truck");
                    break;
                default:
                    Console.WriteLine("Invalid value");
                    break;
            }
            double estimatedPrice;

            if (ParkingDuration <= 2)
            {
                estimatedPrice = (ParkingDuration * PriceHour);
                Console.WriteLine($"Parking duration is: {ParkingDuration} hours");
                Console.WriteLine($"Price before discount is = {estimatedPrice} EGP");
            }
            else
            {
               estimatedPrice= ((ParkingDuration-2)*1.5*PriceHour) + ((ParkingDuration-2) *PriceHour);
                Console.WriteLine($"Parking duration is: {ParkingDuration} hours");
                Console.WriteLine($"Price before discount is = {estimatedPrice} EGP");
            }

            double total;
            switch (MembershipType)
            {
                case 0:
                    total = estimatedPrice;
                    Console.WriteLine($"There is no membership so total price is = {total} EGP");
                break;
                case 1:
                    total = estimatedPrice - 0.1*estimatedPrice;
                    Console.WriteLine($"There is a silver membership so total price is = {total} EGP");
                    break;
                case 2:
                    total = estimatedPrice - 0.2*estimatedPrice;
                    Console.WriteLine($"There is a gold membership so total price is = {total}  EGP");
                    break;
                default:
                    Console.WriteLine("Invalid value");
                    break;


            }

        

        }
    }
}
