using System;
using System.Collections;

namespace TumakovLabs
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();

        private Creator() { }

        public static Building CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building build = new Building(height, floors, apartments, entrances);
            buildings.Add(build.BuildingNumber, build);
            return build;
        }

        public static Building CreateBuild(double height, int floors)
        {
            Building build = new Building(height, floors);
            buildings.Add(build.BuildingNumber, build);
            return build;
        }

        public static bool RemoveBuild(int buildingNumber)
        {
            if (buildings.ContainsKey(buildingNumber))
            {
                buildings.Remove(buildingNumber);
                return true;
            }
            return false;
        }
    }
}
