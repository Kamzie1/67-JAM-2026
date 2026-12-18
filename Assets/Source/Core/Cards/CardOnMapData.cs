using System;
using System.Collections.Generic;

namespace YANG.Core.Cards
{
    [Serializable]
    public class CardOnMapData : CardData
    {
        public List<int> IdWorksOn;
        public ActionOnMap ActionOnMap;
    }
}