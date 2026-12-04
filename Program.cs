namespace Lab3Uml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab 3 - Car Class ===\n");

            // Object created with the constructor with parameters
            Car car1 = new Car("Toyota", "Corolla", 2018);

            // Object created with the default constructor
            Car car2 = new Car();
            car2.Brand = "Peugeot";
            car2.Model = "208";
            car2.Year = 2022;

            car1.DisplayInfo();
            car2.DisplayInfo();
            Console.WriteLine();

            car1.Accelerate(50);
            car1.Accelerate(30);
            car1.DisplayInfo();
            car1.Stop();
            Console.WriteLine();

            int age = car1.GetAge(2026);
            Console.WriteLine($"The {car1.Brand} is {age} years old");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
