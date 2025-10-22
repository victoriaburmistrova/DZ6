class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Car car1 = new Car("Tesla", "Model S", 2022, 4, true, "Electric", 5);
        car1.Start();
        car1.Accelerate(50);
        car1.PlayMusic();
        car1.OpenTrunk();
        car1.ShowPassengers();
        car1.PrintInfo();
        car1.Stop();
        string s2 = string.Empty;
        Console.WriteLine(s2);
        Motorcycle moto1 = new Motorcycle("Yamaha", "MT-07", 2021, false, "sport", 689, "Blue");
        moto1.Start();
        moto1.Accelerate(80);
        moto1.PopWheelie();
        moto1.TurnOnHeadlights();
        moto1.OffRoadMode();
        moto1.ShowInfoMotorcycle();
        moto1.Stop();
    }
}