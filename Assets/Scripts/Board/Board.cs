using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ConnectWord
{
    /// <summary>Deals the tiles of a level, swaps them and checks for solved rows.</summary>
    public class Board : MonoBehaviour
    {
        [SerializeField] private WordTile tilePrefab;
        [SerializeField] private BoardRow[] rows;

        public event Action TilesSwapped;
        public event Action Completed;

        private void Awake()
        {
            foreach (BoardRow row in rows)
                foreach (BoardSlot slot in row.Slots)
                    slot.TileDropped += HandleTileDropped;
        }

        public void Load(LevelData level)
        {
            foreach (BoardRow row in rows) row.Clear();

            if (!level.IsValid)
            {
                Debug.LogError($"{level.name} is not a valid level.", level);
                return;
            }

            DealTiles(CreateTiles(level));
        }

        private List<WordTile> CreateTiles(LevelData level)
        {
            var tiles = new List<WordTile>();

            foreach (WordGroup group in level.Groups)
            {
                foreach (string word in group.Words)
                {
                    WordTile tile = Instantiate(tilePrefab, transform);
                    tile.Setup(word, group);
                    tiles.Add(tile);
                }
            }

            return tiles;
        }

        private void DealTiles(List<WordTile> tiles)
        {
            List<BoardSlot> slots = rows.SelectMany(row => row.Slots).ToList();

            // Deal again if a row is already solved by chance.
            do
            {
                tiles.Shuffle();
                for (int i = 0; i < slots.Count; i++) slots[i].Place(tiles[i]);
            }
            while (rows.Any(row => row.HasMatch));
        }

        private void HandleTileDropped(WordTile tile, BoardSlot target)
        {
            BoardRow targetRow = FindRow(target);
            BoardSlot source = FindSlot(tile);
            if (source == target || targetRow.IsSolved) return;

            WordTile other = target.Tile;
            target.Receive(tile);
            source.Receive(other);
            TilesSwapped?.Invoke();

            SolveMatchingRows();
        }

        private void SolveMatchingRows()
        {
            foreach (BoardRow row in rows)
                if (!row.IsSolved && row.HasMatch) row.Solve();

            if (rows.All(row => row.IsSolved)) Completed?.Invoke();
        }

        private BoardRow FindRow(BoardSlot slot) => rows.First(row => row.Slots.Contains(slot));

        private BoardSlot FindSlot(WordTile tile) =>
            rows.SelectMany(row => row.Slots).First(slot => slot.Tile == tile);
    }
}
