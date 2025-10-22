namespace BuildingsTask
{
    class Building
    {
        private static int lastBuildingNumber = 0;

        private int buildingNumber;     // Уникальный номер здания
        private double height;          // Высота здания в метрах
        private int floors;             // Этаж здания
        private int apartments;         // Количество квартир
        private int entrances;          // Количество подъездов

        public Building()
        {
            buildingNumber = GenerateBuildingNumber();
        }
        private static int GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        public void SetHeight(double h)
        {
            height = h;
        }
        public void SetFloors(int f)
        {
            floors = f;
        }
        public void SetApartments(int a)
        {
            apartments = a;
        }
        public void SetEntrances(int e)
        {
            entrances = e;
        }
        public int GetBuildingNumber()
        {
            return buildingNumber;
        }
        public double GetHeight()
        {
            return height;
        }
        public int GetFloors()
        {
            return floors;
        }
        public int GetApartments()
        {
            return apartments;
        }
        public int GetEntrances()
        {
            return entrances;
        }
        public double GetFloorHeight()
        {
            if (floors > 0)
                return height / floors;
            return 0;
        }
        public int GetApartmentsPerEntrance()
        {
            if (entrances > 0)
                return apartments / entrances;
            return 0;
        }
        public int GetApartmentsPerFloor()
        {
            if (floors > 0)
                return apartments / floors;
            return 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine("Информация о здании:");
            Console.WriteLine($"Уникальный номер: {buildingNumber}");
            Console.WriteLine($"Высота здания: {height} м");
            Console.WriteLine($"Этажность: {floors}");
            Console.WriteLine($"Количество квартир: {apartments}");
            Console.WriteLine($"Количество подъездов: {entrances}");
            Console.WriteLine($"Высота этажа: {GetFloorHeight():F2} м");
            Console.WriteLine($"Квартир в подъезде: {GetApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {GetApartmentsPerFloor()}");
            string s2 = string.Empty;
            Console.WriteLine(s2);
        }
    }
}
