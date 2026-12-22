using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace YANG
{
    public class CardView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text costText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private GameObject selectedFrame;
        [SerializeField, Range(0f, 1f)] private float unplayableAlpha = 0.5f;

        public CardData Card { get; private set; }
        public event Action<CardView> Clicked;

        public void Bind(CardData card)
        {
            Card = card;
            nameText.text = card.CardName;
            costText.text = card.ActionCost.ToString();
            descriptionText.text = card.Description;
            gameObject.SetActive(true);
        }

        public void Unbind()
        {
            Card = null;
            SetSelected(false);
            gameObject.SetActive(false);
        }

        public void SetPlayable(bool playable)
        {
            canvasGroup.alpha = playable ? 1f : unplayableAlpha;
        }

        public void SetSelected(bool selected)
        {
            if (selectedFrame != null) selectedFrame.SetActive(selected);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                Clicked?.Invoke(this);
        }
    }
}
