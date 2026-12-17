using System;
using UnityEngine;
using UnityEngine.UI;

namespace ConnectWord
{
    /// <summary>Base class for popups: fades in and has one action button.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIPanel : MonoBehaviour
    {
        [SerializeField] private Button actionButton;
        [SerializeField] private float fadeDuration = 0.25f;

        private CanvasGroup canvasGroup;

        public event Action ActionClicked;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            actionButton.onClick.AddListener(() => ActionClicked?.Invoke());
        }

        public void Hide() => gameObject.SetActive(false);

        protected void Show()
        {
            gameObject.SetActive(true);
            StartCoroutine(Tween.Run(fadeDuration, progress => canvasGroup.alpha = progress));
        }
    }
}
