using UnityEngine;
using UnityEngine.EventSystems;

namespace ConnectWord
{
    /// <summary>
    /// Base class for anything that can be dragged around the board.
    /// A tile always belongs to a "home" transform and slides back to it when released.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class DraggableTile : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private float slideDuration = 0.15f;
        [SerializeField] private float liftedAlpha = 0.85f;

        private CanvasGroup canvasGroup;
        private RectTransform dragLayer;
        private Transform home;
        private Vector3 grabOffset;
        private bool isDragging;

        protected virtual bool CanDrag => true;

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            dragLayer = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        }

        /// <summary>Moves to a new home instantly.</summary>
        public void SnapTo(Transform newHome)
        {
            home = newHome;
            Land();
        }

        /// <summary>Slides to a new home. A tile in the player's hand starts sliding when it is released.</summary>
        public void SlideTo(Transform newHome)
        {
            home = newHome;
            if (!isDragging) SlideHome();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!CanDrag)
            {
                eventData.pointerDrag = null; // Cancels the drag.
                return;
            }

            isDragging = true;
            grabOffset = transform.position - GetPointerPosition(eventData);
            Lift();
            OnPickedUp();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (isDragging) transform.position = GetPointerPosition(eventData) + grabOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!isDragging) return;

            isDragging = false;
            OnReleased();
            SlideHome();
        }

        protected virtual void OnPickedUp() { }
        protected virtual void OnReleased() { }

        private void SlideHome()
        {
            Lift();
            Vector3 start = transform.position;
            StartCoroutine(Tween.Run(slideDuration, progress =>
            {
                transform.position = Vector3.Lerp(start, home.position, progress);
                if (progress >= 1f) Land();
            }));
        }

        // While lifted, the tile is drawn above the board and lets drops reach the slot below it.
        private void Lift()
        {
            transform.SetParent(dragLayer);
            canvasGroup.blocksRaycasts = false;
            canvasGroup.alpha = liftedAlpha;
        }

        private void Land()
        {
            transform.SetParent(home);
            transform.localPosition = Vector3.zero;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f;
        }

        private Vector3 GetPointerPosition(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                dragLayer, eventData.position, eventData.pressEventCamera, out Vector3 position);
            return position;
        }
    }
}
