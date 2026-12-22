using System;
using System.Collections;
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
        
        [Header("Animation")]
        [SerializeField] private float liftPixels = 60f;
        [SerializeField] private float liftTime = 0.15f;
        [SerializeField] private float minHoldTime = 0.3f;
        [SerializeField] private float flyTime = 0.3f;
        
        private readonly List<CardView> views = new();
        private Player player;

        private void OnTurnStarted(int _) => Refresh();
        
        private void Start()
        {
            player = game.Human;
            player.Changed += Refresh;
            game.TurnStarted += OnTurnStarted;
            Refresh();
        }

        private void OnDestroy()
        {
            if (player != null) player.Changed -= Refresh;
            if (game != null) game.TurnStarted -= OnTurnStarted;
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
                views[i].Bind(card);
                views[i].SetSelected(false);
                views[i].SetPlayable(canAct && player.CanPlay(card));
            }

            drawPile.Show(player.DeckCount);
            discardPile.Show(player.DiscardCount, player.TopDiscard);
        }

        private void OnCardClicked(CardView view)
        {
            if (!views.Contains(view)) return;

            var card = view.Card;
            
            if (game.Phase != TurnPhase.PlayerAction || !game.IsHumanTurn || !player.CanPlay(card))
                return;
            
            views.Remove(view);
            view.transform.SetParent(transform, true);
            view.transform.SetAsLastSibling();
            view.SetPlayable(true);
            
            bool resolved = false;
            Action<int, CardData> handler = null;
            handler = (pid, c) =>
            {
                if (pid != player.playerId || c != card) return;
                resolved = true;
                game.CardPlayed -= handler;
            };
            game.CardPlayed += handler;
            
            bool ok = game.TryPlayCard(player.playerId, card);
            if (!ok)
            {
                game.CardPlayed -= handler;
                Destroy(view.gameObject);
                Refresh();
                return;
            }
            
            StartCoroutine(PlayRoutine(view, () => resolved));
        }
        
        private IEnumerator PlayRoutine(CardView view, Func<bool> isResolved)
        {
            var rect = (RectTransform)view.transform;
            Vector3 start = rect.localPosition;
            
            yield return Tween(rect, start, start + Vector3.up * liftPixels, liftTime);
            
            float held = 0f;
            while (!isResolved() || held < minHoldTime)
            {
                held += Time.deltaTime;
                yield return null;
            }
            
            Vector3 target = transform.InverseTransformPoint(discardPile.transform.position);
            yield return Tween(rect, rect.localPosition, target, flyTime);

            Destroy(view.gameObject);
            Refresh();
        }

        private static IEnumerator Tween(RectTransform rect, Vector3 from, Vector3 to, float duration)
        {
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / duration);
                rect.localPosition = Vector3.Lerp(from, to, k);
                yield return null;
            }
            rect.localPosition = to;
        }
    }
}
