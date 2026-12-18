using UnityEngine;
using YANG.Core.Cards;

namespace YANG.Game
{
    public class CardExecutor : MonoBehaviour
    {
        [SerializeField] private Map map;
        [SerializeField] private Game game;
        public CardsDatabase cardsDatabase;

        public void PlayCard(CardData card, int playerId)
        {
            switch (card)
            {
                case CardOnMapData m:
                    map.Apply(m.ActionOnMap, m.IdWorksOn, playerId);
                    break;

                case CardOnPlayerData p:
                    game.ApplyToPlayer(playerId, p.ActionOnPlayer, p.Bonus);
                    break;

                default:
                    Debug.LogError($"Unknown card type: {card?.GetType().Name}");
                    break;
            }
        }

        public void Reset()
        {
            map.Reset();
        }
        
        public void Move()
        {
            var card = cardsDatabase.GetCard(0);
            if (card == null || card is not CardOnMapData m)
            {
                Debug.LogError($"Card {card} not found");
                return;
            }
            map.Apply(m.ActionOnMap, m.IdWorksOn, game.CurrentPlayerId);     
        }
        
        public void Attack()
        {
            var card = cardsDatabase.GetCard(1);
            if (card == null || card is not CardOnMapData m)
            {
                Debug.LogError($"Card {card} not found");
                return;
            }
            map.Apply(m.ActionOnMap, m.IdWorksOn, game.CurrentPlayerId);     
        }
    }
}