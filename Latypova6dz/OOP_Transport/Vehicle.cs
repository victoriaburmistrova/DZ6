namespace VehicleClass;
abstract class Vehicle
{
    public string Brand { get; set; }    
    public string Model { get; set; }     
    public int Year { get; set; }         
    public double Speed { get; set; }   

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
        Speed = 0;
    }
    public abstract void Start();
    public void Stop()
    {
        Speed = 0;
        Console.WriteLine($"{Brand} {Model} остановился.");
    }
    public void Accelerate(double increment)
    {
        Speed += increment;
        Console.WriteLine($"{Brand} {Model} ускорился до {Speed} км/ч.");
    }
    public void Brake(double decrement)
    {
        Speed -= decrement;
        if (Speed < 0) Speed = 0;
        Console.WriteLine($"{Brand} {Model} снизил скорость до {Speed} км/ч.");
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Марка: {Brand}, Модель: {Model}, Год: {Year}, Скорость: {Speed} км/ч");
    }
}
