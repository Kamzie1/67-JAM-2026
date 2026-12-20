using YANG.Core.Map;

namespace YANG.Core.Units
{
    public class EntityWithHealth : Entity
    {
        public int Health { get; set; }
        protected EntityWithHealth(int id, Position position, int playerId) : base(id, position, playerId)
        {
        }

        public override string ToString() => $"({Id}, {Position}, {PlayerId}, {Health})";
    }
}