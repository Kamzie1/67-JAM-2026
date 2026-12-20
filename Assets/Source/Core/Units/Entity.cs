using YANG.Core.Map;
namespace YANG.Core.Units
{
    public class Entity
    {
        public int Id{get;}
        public Position Position{get;set;}
        public int PlayerId{get;}

        protected Entity(int id, Position position, int playerId)
        {
            Id = id;
            Position = position;
            PlayerId = playerId;
        }
        
        public virtual string DisplayStats()
        {
            return "";
        }

        public override string ToString() => $"({Id}, {Position}, {PlayerId})";
    }
}