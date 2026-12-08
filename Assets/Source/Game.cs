using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace YANG
{
    public class Game : MonoBehaviour
    {
        [SerializeField] private CardExecutor executor;

        [SerializeField] private int playerCount = 2;
        [SerializeField] private int maxActionPoints = 1;
        [SerializeField] private int startingRegen = 2;
        [SerializeField] private int cardsToDraw = 1;
        [SerializeField] private bool autoEndTurnAtZeroPoints = false;
        [SerializeField] private List<CardData> startingDeck = new();
        [SerializeField] private TMP_Text currentPlayerBaner;
        [SerializeField] private TMP_Text TurnBanner;

        private readonly List<Player> players = new();
        
        /// <summary>
        /// temporary for 2 players game (PvE)
        /// </summary>
        public Player Human { get; private set; }
        public Player Bot { get; private set; }
        public bool IsHumanTurn => CurrentPlayerId == Human.playerId;
        /////////////////////

        public IReadOnlyList<Player> Players => players;
        public int CurrentPlayerId { get; private set; }
        public int Turn { get; private set; }
        public TurnPhase Phase { get; private set; } = TurnPhase.NotStarted;
        public CardData PendingCard { get; private set; }
        public Player CurrentPlayer => players[CurrentPlayerId];

        public event Action<int> TurnStarted;
        public event Action<int> TurnEnded;
        public event Action<int, CardData> CardPlayed;
        public event Action PendingCardChanged;

        private void Awake()
        {
            players.Clear();
            for (int i = 0; i < playerCount; i++)
                players.Add(new Player(startingDeck, maxActionPoints, startingRegen, i));

            Human = players[0];
            Bot = players.Count > 1 ? players[1] : null;
        }

        private void Start()
        {
            CurrentPlayerId = 0;
            Turn = 0;
            currentPlayerBaner.text = $"PLAYER {CurrentPlayerId}";
            TurnBanner.text = $"TURN {Turn / 2 + 1}";
            BeginTurn();
        }
        
        private void BeginTurn()
        {
            executor.Reset();
            CurrentPlayer.StartTurn(Turn < 1 ? CurrentPlayer.handSize : cardsToDraw);
            Phase = TurnPhase.PlayerAction;
            TurnStarted?.Invoke(CurrentPlayerId);
        }

        public void EndTurn()
        {
            if (Phase != TurnPhase.PlayerAction) return;

            CurrentPlayer.EndTurn();
            TurnEnded?.Invoke(CurrentPlayerId);

            CurrentPlayerId = (CurrentPlayerId + 1) % players.Count;
            Turn += 1;
            currentPlayerBaner.text = $"PLAYER {CurrentPlayerId}";
            TurnBanner.text = $"TURN {Turn/2 + 1}";
            BeginTurn();
        }

        public bool TryPlayCard(int playerId, CardData card)
        {
            if (Phase != TurnPhase.PlayerAction) return false;
            if (playerId != CurrentPlayerId) return false;

            var player = players[playerId];
            if (!player.PayAndDiscard(card)) return false;

            Phase = TurnPhase.Resolving;
            try
            {
                executor.PlayCard(card, playerId);
            }
            finally
            {
                Phase = TurnPhase.PlayerAction;
            }

            CardPlayed?.Invoke(playerId, card);

            if (autoEndTurnAtZeroPoints && player.CurrentActionPoints <= 0)
                EndTurn();

            return true;
        }
        
        public void CancelPendingCard()
        {
            if (Phase == TurnPhase.ChoosingTarget)
                throw new OperationCanceledException("no cancelation for now"); // executor.CancelMapCard();
        }

        public void ApplyToPlayer(int playerId, ActionOnPlayer action, int bonus)
        {
            if (playerId < 0 || playerId >= players.Count)
            {
                Debug.LogError($"Invalid player id: {playerId}");
                return;
            }

            switch (action)
            {
                case ActionOnPlayer.IncreaseRegen:
                    players[playerId].AddRegen(bonus);
                    break;
            }
        }
    }
}