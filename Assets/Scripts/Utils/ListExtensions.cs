using System.Collections.Generic;
using UnityEngine;

namespace ConnectWord
{
    public static class ListExtensions
    {
        /// <summary>Fisher-Yates shuffle.</summary>
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int other = Random.Range(0, i + 1);
                (list[i], list[other]) = (list[other], list[i]);
            }
        }
    }
}
