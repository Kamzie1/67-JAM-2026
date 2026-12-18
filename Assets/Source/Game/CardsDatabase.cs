using System.Collections.Generic;
using UnityEngine;
using YANG.Game.Cards;

namespace YANG.Game
{
    [CreateAssetMenu(fileName = "CardsDatabase", menuName = "Scriptable Objects/CardsDatabase")]
    public class CardsDatabase : ScriptableObject
    {
        [SerializeField] private List<CardData> cards = new();
        private Dictionary<int, CardData> lookup;

        public Core.Cards.CardData GetCard(int id)
        {
            lookup ??= BuildLookup();
            return lookup.TryGetValue(id, out var card) ? card.Get() : null;
        }

        private Dictionary<int, CardData> BuildLookup()
        {
            var dict = new Dictionary<int, CardData>();
            foreach (var c in cards)
            {
                if (!dict.TryAdd(c.Get().Id, c))
                    Debug.LogError($"Duplicate card id {c.Get().Id} ({c.name})", c);
            }
            return dict;
        }

        private void OnValidate() => lookup = null;
    }
}