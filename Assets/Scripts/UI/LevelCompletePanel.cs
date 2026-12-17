using TMPro;
using UnityEngine;

namespace ConnectWord
{
    public class LevelCompletePanel : UIPanel
    {
        [SerializeField] private TextMeshProUGUI movesText;

        public void Show(int moves)
        {
            movesText.text = $"Moves: {moves}";
            Show();
        }
    }
}
