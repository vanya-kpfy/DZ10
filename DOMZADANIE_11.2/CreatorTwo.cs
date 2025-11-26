using System.Collections;

namespace DOMZADANIE_11._2
{
    public class CreatorTwo
    {
        private static Hashtable buildings = new Hashtable();

        private CreatorTwo() { } //Закрытый класс

        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            BuildingTwo building = new BuildingTwo(height, floors, apartments, entrances);
            buildings[building.BuildingNumber] = building;
            return building.BuildingNumber;
        }

        public static int CreateBuild(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            BuildingTwo building = new BuildingTwo(buildingNumber, height, floors, apartments, entrances);
            buildings[buildingNumber] = building;
            return buildingNumber;
        }

        public static BuildingTwo GetBuilding(int buildingNumber)
        {
            return buildings[buildingNumber] as BuildingTwo;
        }

        public static bool RemoveBuilding(int buildingNumber)
        {
            if (buildings.Contains(buildingNumber))
            {
                buildings.Remove(buildingNumber);
                return true;
            }
            return false;
        }
    }
}