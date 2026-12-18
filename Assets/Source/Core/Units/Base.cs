using YANG.Core.Map;

namespace YANG.Core.Units
{
    public class Base : EntityWithHealth 
    {
        public Base(int id, Position position, int playerId, int health = 10) : base(id, position, playerId)
        {
            Health = health;
        }

        public override string DisplayStats()
        {
            return $"HEALTH: {Health}";
        }
    }
}