using System.Collections.Generic;
using UnityEngine;
using YANG.Game.Cards;

namespace YANG.Game
{
    [CreateAssetMenu(fileName = "CardsDatabase", menuName = "Scriptable Objects/CardsDatabase")]
    public class CardsDatabase : ScriptableObject
    {
        [SerializeField] private List<CardData> cards = new();
        public Dictionary<int, Core.Cards.CardData> Lookup { get;  private set; }

        public Core.Cards.CardData GetCard(int id)
        {
            Lookup ??= BuildLookup();
            return Lookup.TryGetValue(id, out var card) ? card : null;
        }

        private Dictionary<int, Core.Cards.CardData> BuildLookup()
        {
            var dict = new Dictionary<int, Core.Cards.CardData>();
            foreach (var c in cards)
            {
                if (!dict.TryAdd(c.Get().Id, c.Get()))
                    Debug.LogError($"Duplicate card id {c.Get().Id} ({c.name})", c);
            }
            return dict;
        }

        private void OnValidate() => Lookup = null;
    }
}