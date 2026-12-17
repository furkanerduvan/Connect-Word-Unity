using System;
using System.Collections;
using UnityEngine;

namespace ConnectWord
{
    public static class Tween
    {
        /// <summary>Calls <paramref name="onUpdate"/> every frame with an eased value going from 0 to 1.</summary>
        public static IEnumerator Run(float duration, Action<float> onUpdate)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                onUpdate(Mathf.SmoothStep(0f, 1f, time / duration));
                yield return null;
            }

            onUpdate(1f);
        }
    }
}
