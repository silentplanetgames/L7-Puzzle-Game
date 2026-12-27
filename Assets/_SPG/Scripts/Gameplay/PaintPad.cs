using UnityEngine;

namespace L7
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class PaintPad : MonoBehaviour
    {
        [SerializeField] private Pigment _color;
        [SerializeField] private Palette _palette;
        [SerializeField] private SpriteRenderer _strip;
        [SerializeField] private SpriteRenderer _beacon;
        [SerializeField] private SpriteRenderer _light;
        [SerializeField, Range(0f, 1f)] private float _glowStrength = 0.48f;
        [SerializeField, Min(0f)] private float _pulseSpeed = 3f;
        [SerializeField, Min(0f)] private float _bobHeight = 0.07f;

        private Vector3 _home;
        public Pigment Output => _color;

        private void Start()
        {
            _home = _beacon.transform.localPosition;
            _beacon.color = _strip.color = _palette.Light(_color);
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * _pulseSpeed);
            _beacon.transform.localPosition = _home + Vector3.up * (wave * _bobHeight);
            Color tint = _strip.color;
            tint.a = (0.8f + 0.2f * wave) * _glowStrength;
            _light.color = tint;
        }

        private void OnTriggerEnter2D(Collider2D other) => Paint(other);
        private void OnTriggerStay2D(Collider2D other) => Paint(other);

        private void Paint(Collider2D other)
        {
            // The shallow sensor covers Scooter's feet. A jump can skip a pad.
            if (other.TryGetComponent(out ScooterPaint paint) && paint.Current != _color &&
                other.TryGetComponent(out ScooterMotor motor) && motor.IsGrounded)
                paint.Apply(_color);
        }
    }
}
