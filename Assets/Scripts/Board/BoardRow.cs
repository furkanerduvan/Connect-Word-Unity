using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace ConnectWord
{
    /// <summary>Four slots that are solved when all their tiles share the same group.</summary>
    public class BoardRow : MonoBehaviour
    {
        [SerializeField] private BoardSlot[] slots;
        [SerializeField] private TextMeshProUGUI categoryText;

        public IReadOnlyList<BoardSlot> Slots => slots;
        public bool IsSolved { get; private set; }
        public bool HasMatch => slots.All(slot => slot.Tile.Group == slots[0].Tile.Group);

        public void Clear()
        {
            IsSolved = false;
            categoryText.text = string.Empty;
            foreach (BoardSlot slot in slots) slot.Clear();
        }

        public void Solve()
        {
            WordGroup group = slots[0].Tile.Group;

            IsSolved = true;
            categoryText.text = group.CategoryName;
            foreach (BoardSlot slot in slots) slot.Tile.Solve();
        }
    }
}
