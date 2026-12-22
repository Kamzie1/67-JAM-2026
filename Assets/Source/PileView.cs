using TMPro;
using UnityEngine;

namespace YANG
{
    public class PileView : MonoBehaviour
    {
        [SerializeField] private TMP_Text countText;
        [SerializeField] private TMP_Text topCardText;
        [SerializeField] private GameObject emptyIndicator;

        public void Show(int count, CardData top = null)
        {
            countText.text = count.ToString();
            if (topCardText != null) topCardText.text = top != null ? top.CardName : string.Empty;
            if (emptyIndicator != null) emptyIndicator.SetActive(count == 0);
        }
    }
}
