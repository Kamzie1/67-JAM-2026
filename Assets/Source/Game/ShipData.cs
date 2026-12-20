using UnityEngine;

namespace YANG.Game
{
    [CreateAssetMenu(fileName = "ShipsData", menuName = "Scriptable Objects/ShipsData")]
    public class ShipData : ScriptableObject
    {
        [SerializeField] private Core.Units.ShipData data;
        [SerializeField] private Sprite unitSprite;

        public int Id => data.id;
        public string ShipName => data.shipName;
        public string Description => data.description;
        public int Movement => data.movement;
        public int Range => data.range;
        public int Damage => data.damage;
        public int Health => data.health;
        public Sprite UnitSprite => unitSprite;
        public Core.Units.ShipData Data => data;
    }
}