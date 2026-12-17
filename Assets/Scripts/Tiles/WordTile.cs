using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ConnectWord
{
    /// <summary>A draggable tile that shows a word and knows which group it belongs to.</summary>
    public class WordTile : DraggableTile
    {
        [SerializeField] private TextMeshProUGUI wordText;
        [SerializeField] private Image background;
        [SerializeField] private Color solvedTextColor = Color.white;
        [SerializeField] private float pickedUpScale = 1.08f;
        [SerializeField] private float solvedStartScale = 0.85f;
        [SerializeField] private float solveDuration = 0.25f;

        private bool isSolved;

        public WordGroup Group { get; private set; }

        protected override bool CanDrag => !isSolved;

        public void Setup(string word, WordGroup group)
        {
            Group = group;
            wordText.text = word;
            name = $"Tile - {word}";
        }

        /// <summary>Locks the tile and paints it with its group color.</summary>
        public void Solve()
        {
            isSolved = true;
            wordText.color = solvedTextColor;

            Color startColor = background.color;
            StartCoroutine(Tween.Run(solveDuration, progress =>
            {
                background.color = Color.Lerp(startColor, Group.Color, progress);
                transform.localScale = Vector3.one * Mathf.Lerp(solvedStartScale, 1f, progress);
            }));
        }

        protected override void OnPickedUp() => transform.localScale = Vector3.one * pickedUpScale;

        protected override void OnReleased() => transform.localScale = Vector3.one;
    }
}
