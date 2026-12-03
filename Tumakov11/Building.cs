using System;

namespace TumakovLabs
{
    public class Building
    {
        private static int lastBuildingNumber = 0;
        private int buildingNumber;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        public int BuildingNumber
        {
            get { return buildingNumber; }
        }

        internal Building(double height, int floors, int apartments, int entrances)
        {
            this.buildingNumber = GenerateBuildingNumber();
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }

        internal Building(double height, int floors)
        {
            this.buildingNumber = GenerateBuildingNumber();
            this.height = height;
            this.floors = floors;
            this.apartments = 0;
            this.entrances = 1;
        }

        private static int GenerateBuildingNumber()
        {
            lastBuildingNumber++;
            return lastBuildingNumber;
        }

        public void ShowBuildingDetails()
        {
            Console.WriteLine($"Здание №{buildingNumber}: высота {height} м, этажей: {floors}, квартир: {apartments}, подъездов: {entrances}");
        }
    }
}
