using System;

namespace YANG.Core.Cards
{
    [Serializable]
    public abstract class CardData
    {
        public int Id;
        public string CardName;
        public string Description;
        public int Cost;
    }
}