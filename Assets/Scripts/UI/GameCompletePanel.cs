using TMPro;
using UnityEngine;

namespace ConnectWord
{
    public class GameCompletePanel : UIPanel
    {
        [SerializeField] private TextMeshProUGUI summaryText;

        public void Show(int levelCount)
        {
            summaryText.text = $"You finished all {levelCount} levels!";
            Show();
        }
    }
}
