using UnityEngine;

namespace YANG.Game.Cards
{
    [CreateAssetMenu(fileName = "CardOnPlayerData", menuName = "Scriptable Objects/CardOnPlayerData")]
    public class CardOnPlayerData : CardData
    {
        public Core.Cards.CardOnPlayerData Data;
        public override Core.Cards.CardData Get() => Data;
    }
}