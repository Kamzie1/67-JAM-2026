using UnityEngine;

namespace YANG.Game.Cards
{
    [CreateAssetMenu(fileName = "CardOnMapData", menuName = "Scriptable Objects/CardOnMapData")]
    public class CardOnMapData : CardData
    {
        public Core.Cards.CardOnMapData Data;
        public override Core.Cards.CardData Get() => Data;
    }
}