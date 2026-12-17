using System.Collections.Generic;
using UnityEngine;

namespace ConnectWord
{
    [CreateAssetMenu(fileName = "NewLevel", menuName = "Connect Word/Level")]
    public class LevelData : ScriptableObject
    {
        public const int GroupCount = 4;
        public const int WordsPerGroup = 4;

        [SerializeField] private List<WordGroup> groups = new List<WordGroup>();

        public IReadOnlyList<WordGroup> Groups => groups;

        public bool IsValid =>
            groups.Count == GroupCount &&
            groups.TrueForAll(group => group.Words.Count == WordsPerGroup);

        private void OnValidate()
        {
            if (!IsValid)
                Debug.LogWarning($"{name} needs {GroupCount} groups with {WordsPerGroup} words each.", this);
        }
    }
}
