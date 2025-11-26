using System;

namespace Tymakov11_DZ10.DOMZADANIE_11._1
{
    public class Building
    {
        private static int lastBuildingNumber = 0;

        private int buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        public int BuildingNumber { get { return buildingNumber; } }
        public double Height { get { return height; } }
        public int Floors { get { return floors; } }
        public int Apartments { get { return apartments; } }
        public int Entrances { get { return entrances; } }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            buildingNumber = GenerateBuildingNumber();
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        internal Building(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            this.buildingNumber = buildingNumber;
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        public double FloorHeight()
        {
            return floors > 0 ? Math.Round(height / floors, 2) : 0;
        }

        public int ApartmentsPerEntrance()
        {
            return entrances > 0 ? apartments / entrances : 0;
        }

        public int ApartmentsPerFloor()
        {
            return (entrances > 0 && floors > 0) ? apartments / (entrances * floors) : 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Здание {buildingNumber}");
            Console.WriteLine($"Высота: {height} м, Этажей: {floors}");
            Console.WriteLine($"Квартир: {apartments}, Подъездов: {entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight()} м");
            Console.WriteLine($"Квартир в подъезде: {ApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {ApartmentsPerFloor()}");
        }
        private static int GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }
    }
}