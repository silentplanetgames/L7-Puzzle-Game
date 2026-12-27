using UnityEngine;

namespace L7
{
    /// <summary>Moves a non-rotating square. Input supplies intent, physics resolves collisions.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class ScooterMotor : MonoBehaviour
    {
        [Header("Horizontal movement")]
        [SerializeField, Min(0f), Tooltip("Top speed in world units per second.")]
        private float _moveSpeed = 6.5f;
        [SerializeField, Min(0.1f), Tooltip("Acceleration when moving on the ground, in units per second squared.")]
        private float _groundAcceleration = 55f;
        [SerializeField, Min(0.1f), Tooltip("Deceleration when releasing movement on the ground.")]
        private float _groundBraking = 75f;
        [SerializeField, Min(0.1f), Tooltip("Steering and braking while airborne.")]
        private float _airAcceleration = 34f;

        [Header("Jump and fall")]
        [SerializeField, Min(0f), Tooltip("Vertical launch speed in units per second. Independent of body mass.")]
        private float _jumpSpeed = 10.5f;
        [SerializeField, Min(0.01f), Tooltip("Gravity multiplier while rising. Higher values shorten the jump.")]
        private float _riseGravityScale = 3.5f;
        [SerializeField, Min(0.01f), Tooltip("Gravity multiplier on the way down.")]
        private float _fallGravityScale = 5f;
        [SerializeField, Min(0.1f), Tooltip("Downward speed limit in units per second.")]
        private float _maxFallSpeed = 18f;
        [SerializeField, Range(0f, 0.4f), Tooltip("Seconds a jump is allowed after leaving a ledge.")]
        private float _coyoteTime = 0.1f;
        [SerializeField, Range(0f, 0.4f), Tooltip("Seconds to remember a jump pressed before landing.")]
        private float _jumpBuffer = 0.12f;

        [Header("Ground detection")]
        [SerializeField, Tooltip("Solid platform layers. Keep Scooter on a separate layer.")]
        private LayerMask _groundLayers = 1 << 6;
        [SerializeField, Range(0.01f, 0.2f), Tooltip("Distance below the feet to check for a supporting surface.")]
        private float _groundProbe = 0.055f;
        [SerializeField, Range(0f, 0.4f), Tooltip("Amount trimmed from each side of the foot probe in world units.")]
        private float _footInset = 0.04f;

        private readonly RaycastHit2D[] _floorHit = new RaycastHit2D[1];
        private Rigidbody2D _body;
        private BoxCollider2D _box;
        private RigidbodyConstraints2D _previousConstraints;
        private float _moveAxis;
        private float _jumpRemaining = -1f;
        private float _graceRemaining = -1f;
        private bool _locked;

        public bool IsGrounded { get; private set; }
        public Vector2 Velocity => _body.linearVelocity;

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _box = GetComponent<BoxCollider2D>();
        }

        public void SetMove(float axis) => _moveAxis = Mathf.Clamp(axis, -1f, 1f);

        public void RequestJump()
        {
            if (!_locked)
                _jumpRemaining = _jumpBuffer;
        }

        public void SetLocked(bool locked)
        {
            if (_locked == locked)
                return;

            _locked = locked;
            if (locked)
            {
                _jumpRemaining = _graceRemaining = -1f;
                _body.linearVelocity = Vector2.zero;
                _previousConstraints = _body.constraints;
                _body.constraints = RigidbodyConstraints2D.FreezeAll;
            }
            else
            {
                _body.constraints = _previousConstraints;
            }
        }

        private void FixedUpdate()
        {
            if (_locked)
                return;

            float dt = Time.fixedDeltaTime;
            Vector2 velocity = _body.linearVelocity;
            IsGrounded = velocity.y <= 0.01f && HasFloor();
            _graceRemaining = IsGrounded ? _coyoteTime : _graceRemaining - dt;

            float acceleration = IsGrounded ? _groundAcceleration : _airAcceleration;
            if (IsGrounded && _moveAxis == 0f)
                acceleration = _groundBraking;

            velocity.x = Mathf.MoveTowards(velocity.x, _moveAxis * _moveSpeed, acceleration * dt);

            // Test before decrementing so a zero buffer still accepts a press on this tick.
            if (_jumpRemaining >= 0f && _graceRemaining >= 0f)
            {
                velocity.y = _jumpSpeed;
                IsGrounded = false;
                _jumpRemaining = _graceRemaining = -1f;
            }
            _jumpRemaining -= dt;

            _body.gravityScale = velocity.y > 0f ? _riseGravityScale : _fallGravityScale;
            // The solver adds gravity after FixedUpdate. Account for it at terminal speed.
            float gravityStep = Physics2D.gravity.y * _body.gravityScale * dt;
            velocity.y = Mathf.Max(velocity.y, Mathf.Min(0f, -_maxFallSpeed - gravityStep));
            _body.linearVelocity = velocity;
        }

        private bool HasFloor()
        {
            Bounds bounds = _box.bounds;
            Vector2 probe = new Vector2(Mathf.Max(0.01f, bounds.size.x - 2f * _footInset), 0.02f);
            float distance = bounds.extents.y - probe.y * 0.5f + _groundProbe;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(_groundLayers.value & ~(1 << gameObject.layer));
            filter.SetNormalAngle(45f, 135f); // Ignore the side faces of doors and ledges.
            return Physics2D.BoxCast(bounds.center, probe, 0f, Vector2.down, filter, _floorHit, distance) > 0;
        }
    }
}
