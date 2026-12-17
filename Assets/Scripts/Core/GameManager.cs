using System.Collections;
using UnityEngine;

namespace ConnectWord
{
    /// <summary>Runs the game flow: load a level, count moves, show the result, continue.</summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Levels")]
        [SerializeField] private LevelData[] levels;
        [SerializeField] private float resultDelay = 0.8f;

        [Header("References")]
        [SerializeField] private Board board;
        [SerializeField] private HudView hud;
        [SerializeField] private LevelCompletePanel levelCompletePanel;
        [SerializeField] private GameCompletePanel gameCompletePanel;

        private int levelIndex;
        private int moves;

        private int NextLevelIndex => (levelIndex + 1) % levels.Length;
        private bool IsLastLevel => levelIndex == levels.Length - 1;

        private void Awake()
        {
            Input.multiTouchEnabled = false; // Only one tile can be dragged at a time.

            board.TilesSwapped += CountMove;
            board.Completed += FinishLevel;
            hud.RestartClicked += RestartLevel;
            levelCompletePanel.ActionClicked += LoadNextLevel;
            gameCompletePanel.ActionClicked += LoadNextLevel;
        }

        private void Start() => LoadLevel(LevelProgress.Load(levels.Length));

        private void LoadLevel(int index)
        {
            StopAllCoroutines(); // A restart cancels a pending result panel.
            levelCompletePanel.Hide();
            gameCompletePanel.Hide();

            levelIndex = index;
            moves = 0;
            hud.SetLevel(levelIndex + 1);
            hud.SetMoves(moves);
            board.Load(levels[levelIndex]);
        }

        private void RestartLevel() => LoadLevel(levelIndex);

        // After the last level this goes back to the first one.
        private void LoadNextLevel() => LoadLevel(NextLevelIndex);

        private void CountMove()
        {
            moves++;
            hud.SetMoves(moves);
        }

        private void FinishLevel()
        {
            LevelProgress.Save(NextLevelIndex);
            StartCoroutine(ShowResult());
        }

        private IEnumerator ShowResult()
        {
            yield return new WaitForSeconds(resultDelay);

            if (IsLastLevel) gameCompletePanel.Show(levels.Length);
            else levelCompletePanel.Show(moves);
        }
    }
}
