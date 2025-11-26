using System.Collections;

namespace Tymakov11_DZ10.DOMZADANIE_11._1
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();

        private Creator() { } //Закрытый класс

        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            buildings[building.BuildingNumber] = building;
            return building.BuildingNumber;
        }

        public static int CreateBuild(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(buildingNumber, height, floors, apartments, entrances);
            buildings[buildingNumber] = building;
            return buildingNumber;
        }

        public static Building GetBuilding(int buildingNumber)
        {
            return buildings[buildingNumber] as Building;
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