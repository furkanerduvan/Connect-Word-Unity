using System;
using System.Collections.Generic;
using UnityEngine;

namespace ConnectWord
{
    [Serializable]
    public class WordGroup
    {
        [SerializeField] private string categoryName;
        [SerializeField] private Color groupColor = Color.white;
        [SerializeField] private List<string> words = new List<string>();

        public string CategoryName => categoryName;
        public Color Color => groupColor;
        public IReadOnlyList<string> Words => words;
    }
}
