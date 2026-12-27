using UnityEngine;

namespace L7
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class MatchSocket : MonoBehaviour
    {
        [Header("Matching")]
        [SerializeField] private Pigment _required;
        [SerializeField] private SlidingDoor _door;
        [SerializeField, Range(0.04f, 0.5f), Tooltip("How close Scooter's center must be on either axis, in world units.")]
        private float _tolerance = 0.16f;

        [Header("Feedback")]
        [SerializeField] private Palette _palette;
        [SerializeField] private SpriteRenderer _outline;
        [SerializeField] private SpriteRenderer _marker;
        [SerializeField] private SpriteRenderer _signal;
        [SerializeField] private Sprite _check;
        [SerializeField] private SpriteRenderer _light;
        [SerializeField, Range(0f, 1f)] private float _glowStrength = 0.32f;
        [SerializeField, Min(0.01f)] private float _pulseSpeed = 3.2f;
        [SerializeField, Min(0.01f)] private float _flashDuration = 0.38f;

        private float _flash;
        public bool Solved { get; private set; }
        public Pigment Required => _required;

        private void Start()
        {
            _outline.color = _marker.color = _signal.color = _palette.Light(_required);
        }

        private void Update()
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * _pulseSpeed);
            _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime / _flashDuration);
            Color light = _palette.Light(_required);
            light.a = Mathf.Clamp01(_flash + _glowStrength * (Solved ? 0.25f : 0.55f + 0.45f * pulse));
            _light.color = light;
        }

        private void OnTriggerEnter2D(Collider2D other) => CheckFit(other);
        private void OnTriggerStay2D(Collider2D other) => CheckFit(other);

        private void CheckFit(Collider2D other)
        {
            if (Solved || !other.TryGetComponent(out ScooterPaint paint) || paint.Current != _required)
                return;

            Vector2 delta = other.bounds.center - transform.position;
            if (Mathf.Abs(delta.y) > _tolerance ||
                !other.TryGetComponent(out ScooterMotor motor) || !motor.IsGrounded)
                return;

            // A higher Inspector speed can move past the entire tolerance window in one tick.
            float halfStep = Mathf.Abs(motor.Velocity.x) * Time.fixedDeltaTime * 0.5f;
            if (Mathf.Abs(delta.x) > Mathf.Max(_tolerance, halfStep))
                return;

            Solved = true;
            _door.Open();
            _marker.sprite = _check;
            Color dim = _outline.color;
            dim.a = 0.32f;
            _outline.color = dim;
            _flash = 1f;
        }
    }
}
