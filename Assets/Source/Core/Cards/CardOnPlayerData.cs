using System;
using YANG.Core.Cards;

namespace YANG.Core.Cards
{
    [Serializable]
    public class CardOnPlayerData : CardData
    {
        public int Bonus;
        public ActionOnPlayer ActionOnPlayer;
    }
}