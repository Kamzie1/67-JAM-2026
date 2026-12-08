using System.Collections.Generic;
using UnityEngine;

namespace YANG
{
    public class CardHud : MonoBehaviour
    {
        [SerializeField] private Game game;
        [SerializeField] private PileView drawPile;
        [SerializeField] private PileView discardPile;
        [SerializeField] private RectTransform handRoot;
        [SerializeField] private CardView cardPrefab;

        private readonly List<CardView> views = new();
        private Player player;
        private CardView pendingView;

        private void OnTurnStarted(int _) => Refresh();
        
        private void Start()
        {
            player = game.Human;
            player.Changed += Refresh;
            game.TurnStarted += OnTurnStarted;
            game.PendingCardChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (player != null) player.Changed -= Refresh;
            if (game == null) return;
            game.TurnStarted -= OnTurnStarted;
            game.PendingCardChanged -= Refresh;
        }

        private void Update()
        {
            if (game.Phase == TurnPhase.ChoosingTarget
                && (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)))
            {
                game.CancelPendingCard();
            }
        }

        private void Refresh()
        {
            if (game.PendingCard == null) pendingView = null;

            bool canAct = game.Phase == TurnPhase.PlayerAction && game.IsHumanTurn;
            var hand = player.Hand;

            while (views.Count < hand.Count)
            {
                var view = Instantiate(cardPrefab, handRoot);
                view.Clicked += OnCardClicked;
                views.Add(view);
            }

            for (int i = 0; i < views.Count; i++)
            {
                if (i >= hand.Count)
                {
                    views[i].Unbind();
                    continue;
                }

                var card = hand[i];
                bool selected = views[i] == pendingView;

                views[i].Bind(card);
                views[i].SetSelected(selected);
                views[i].SetPlayable(selected || (canAct && player.CanPlay(card)));
            }

            drawPile.Show(player.DeckCount);
            discardPile.Show(player.DiscardCount, player.TopDiscard);
        }

        private void OnCardClicked(CardView view)
        {
            if (game.Phase == TurnPhase.ChoosingTarget)
            {
                if (view == pendingView) game.CancelPendingCard();
                return;
            }

            if (game.TryPlayCard(player.playerId, view.Card) && game.PendingCard != null)
            {
                pendingView = view;
                Refresh();
            }
        }
    }
}
