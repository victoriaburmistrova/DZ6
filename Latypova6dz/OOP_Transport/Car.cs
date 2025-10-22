using VehicleClass;
class Car : Vehicle
{
    public int Doors { get; set; }         
    public bool IsElectric { get; set; }  
    public string FuelType { get; set; }   
    public int Passengers { get; set; }  
    public Car(string brand, string model, int year, int doors, bool isElectric, string fuelType, int passengers)
        : base(brand, model, year)
    {
        Doors = doors;
        IsElectric = isElectric;
        FuelType = fuelType;
        Passengers = passengers;
    }
    public Car(string brand, string model, int year) : base(brand, model, year)
    {
        Doors = 4;
        IsElectric = false;
        FuelType = "Бензин";
        Passengers = 5;
    }
    public override void Start()
    {
        Console.WriteLine($"{Brand} {Model} завелся и готов к движению!");
    }
    public void OpenTrunk()
    {
        Console.WriteLine($"{Brand} {Model}: багажник открыт.");
    }
    public void CloseTrunk()
    {
        Console.WriteLine($"{Brand} {Model}: багажник закрыт.");
    }
    public void PlayMusic()
    {
        Console.WriteLine($"{Brand} {Model}: музыка играет.");
    }
    public void ShowPassengers()
    {
        Console.WriteLine($"{Brand} {Model} перевозит {Passengers} пассажиров.");
    }
}
