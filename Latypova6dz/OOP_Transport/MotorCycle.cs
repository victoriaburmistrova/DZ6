using VehicleClass;

class Motorcycle : Vehicle
{
    public bool HasSidecar { get; set; }   // Наличие коляски
    public string Type { get; set; }       // Тип мотоцикла (sport, cruiser)
    public int EngineCapacity { get; set; } // Объем двигателя
    public string Color { get; set; }

    // Конструктор с полным набором параметров
    public Motorcycle(string brand, string model, int year, bool hasSidecar, string type, int engineCapacity, string color)
        : base(brand, model, year)
    {
        HasSidecar = hasSidecar;
        Type = type;
        EngineCapacity = engineCapacity;
        Color = color;
    }

    // Конструктор минимальный
    public Motorcycle(string brand, string model, int year) : base(brand, model, year)
    {
        HasSidecar = false;
        Type = "sport";
        EngineCapacity = 600;
        Color = "Black";
    }

    // Переопределяем абстрактный метод
    public override void Start()
    {
        Console.WriteLine($"{Brand} {Model} завелся и готов к поездке!");
    }

    // Дополнительные методы
    public void PopWheelie()
    {
        Console.WriteLine($"{Brand} {Model} делает колесо вверх!");
    }

    public void TurnOnHeadlights()
    {
        Console.WriteLine($"{Brand} {Model}: фары включены.");
    }

    public void OffRoadMode()
    {
        Console.WriteLine($"{Brand} {Model} переключен в внедорожный режим.");
    }

    public void ShowInfoMotorcycle()
    {
        Console.WriteLine($"{Brand} {Model}, тип: {Type}, двигатель: {EngineCapacity} см³, цвет: {Color}, коляска: {HasSidecar}");
    }
}