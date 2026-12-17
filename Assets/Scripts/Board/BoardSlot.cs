using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ConnectWord
{
    /// <summary>A cell of the board. Holds one tile and reports tiles dropped on it.</summary>
    public class BoardSlot : MonoBehaviour, IDropHandler
    {
        public event Action<WordTile, BoardSlot> TileDropped;

        public WordTile Tile { get; private set; }

        /// <summary>Puts a tile here instantly.</summary>
        public void Place(WordTile tile)
        {
            Tile = tile;
            tile.SnapTo(transform);
        }

        /// <summary>Takes a tile from another slot with an animation.</summary>
        public void Receive(WordTile tile)
        {
            Tile = tile;
            tile.SlideTo(transform);
        }

        public void Clear()
        {
            if (Tile != null) Destroy(Tile.gameObject);
            Tile = null;
        }

        public void OnDrop(PointerEventData eventData)
        {
            GameObject dragged = eventData.pointerDrag;
            if (dragged != null && dragged.TryGetComponent(out WordTile tile))
                TileDropped?.Invoke(tile, this);
        }
    }
}
