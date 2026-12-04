namespace Lab3Uml
{
    internal class Car
    {
        // Properties
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Speed { get; set; }

        // Default constructor
        public Car()
        {
            Brand = "Unknown";
            Model = "Unknown";
            Year = 2000;
            Speed = 0;
        }

        // Constructor with parameters
        public Car(string brand, string model, int year)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Speed = 0;
        }

        // Method with no parameter and no return value
        public void DisplayInfo()
        {
            Console.WriteLine($"Car: {Brand} {Model} ({Year}) - Speed: {Speed} km/h");
        }

        // Method with a parameter
        public void Accelerate(int amount)
        {
            Speed = Speed + amount;
            Console.WriteLine($"{Brand} accelerates to {Speed} km/h");
        }

        // Method with no parameter
        public void Stop()
        {
            Speed = 0;
            Console.WriteLine($"{Brand} has stopped");
        }

        // Method with a parameter and a return value
        public int GetAge(int currentYear)
        {
            return currentYear - Year;
        }
    }
}
