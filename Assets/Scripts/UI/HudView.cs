using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ConnectWord
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI movesText;
        [SerializeField] private Button restartButton;

        public event Action RestartClicked;

        private void Awake() => restartButton.onClick.AddListener(() => RestartClicked?.Invoke());

        public void SetLevel(int number) => levelText.text = $"Level {number}";

        public void SetMoves(int moves) => movesText.text = $"Moves: {moves}";
    }
}
