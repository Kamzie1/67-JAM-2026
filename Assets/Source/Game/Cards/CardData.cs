using UnityEngine;

namespace YANG.Game.Cards
{
    public abstract class CardData : ScriptableObject
    {
        public abstract Core.Cards.CardData Get();
    }
}