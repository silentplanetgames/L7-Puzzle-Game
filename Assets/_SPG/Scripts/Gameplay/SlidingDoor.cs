using UnityEngine;

namespace L7
{
    [DisallowMultipleComponent, RequireComponent(typeof(BoxCollider2D))]
    public sealed class SlidingDoor : MonoBehaviour
    {
        [SerializeField, Tooltip("Moving panel only. The frame stays at floor level.")]
        private Transform _panel;
        [SerializeField, Min(0.01f), Tooltip("Seconds for the panel to retract into the floor.")]
        private float _openTime = 0.44f;
        [SerializeField, Min(0f), Tooltip("Vertical retraction in local units.")]
        private float _travel = 3.55f;

        private Vector3 _closed;
        private BoxCollider2D _barrier;
        private float _progress;
        public bool IsOpen { get; private set; }

        private void Awake()
        {
            _barrier = GetComponent<BoxCollider2D>();
            _closed = _panel.localPosition;
        }

        public void Open()
        {
            if (IsOpen)
                return;
            IsOpen = true;
            // The player is still at the socket when the animation begins.
            _barrier.enabled = false;
        }

        private void Update()
        {
            if (!IsOpen || _progress >= 1f)
                return;
            _progress = Mathf.Min(1f, _progress + Time.deltaTime / _openTime);
            _panel.localPosition = _closed + Vector3.down * Mathf.SmoothStep(0f, _travel, _progress);
        }
    }
}
