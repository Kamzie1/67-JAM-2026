using System;

namespace YANG.Core.Units
{
    [Serializable]
    public class ShipData
    {
        public int id;
        public string shipName;
        public string description;
        public int movement;
        public int range;
        public int damage;
        public int health;
    }
}