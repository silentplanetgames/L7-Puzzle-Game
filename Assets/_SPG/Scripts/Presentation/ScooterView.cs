using UnityEngine;

namespace L7
{
    [RequireComponent(typeof(ScooterMotor), typeof(ScooterPaint))]
    public sealed class ScooterView : MonoBehaviour
    {
        [Header("Appearance")]
        [SerializeField] private Palette _palette;
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private SpriteRenderer _halo;
        [SerializeField, Min(1f)] private float _haloSize = 3.4f;
        [SerializeField, Range(0f, 1f)] private float _haloStrength = 0.7f;
        [SerializeField, Min(0.01f)] private float _paintFlashSeconds = 0.42f;

        [Header("Foot dust")]
        [SerializeField] private Sprite _dustSprite;
        [SerializeField, Range(4, 64), Tooltip("Allocated once when the scene starts.")]
        private int _poolSize = 24;
        [SerializeField, Min(0.02f)] private float _spacing = 0.28f;
        [SerializeField, Range(0f, 2f)] private float _minSpeed = 0.5f;
        [SerializeField, Min(0.01f)] private float _lifetime = 0.38f;
        [SerializeField, Range(0.01f, 0.4f)] private float _size = 0.12f;
        [SerializeField, Min(0f)] private float _drift = 1.45f;
        [SerializeField, Min(0f)] private float _lift = 1.15f;
        [SerializeField, Range(0, 16)] private int _landingCount = 8;

        private struct Puff
        {
            public SpriteRenderer Sprite;
            public Vector3 Velocity;
            public float Life;
            public float Size;
            public Color Tint;
        }

        private ScooterPaint _paint;
        private ScooterMotor _motor;
        private Transform _pool;
        private Puff[] _puffs;
        private int _next;
        private float _distance;
        private float _flash;
        private bool _wasGrounded;
        private bool _hasLanded;

        private void Awake()
        {
            _paint = GetComponent<ScooterPaint>();
            _motor = GetComponent<ScooterMotor>();
            _pool = new GameObject("Dust (pooled)").transform;
            _puffs = new Puff[_poolSize];
            for (int i = 0; i < _puffs.Length; i++)
            {
                var dust = new GameObject("Puff").AddComponent<SpriteRenderer>();
                dust.transform.SetParent(_pool, false);
                dust.sprite = _dustSprite;
                dust.sortingOrder = _body.sortingOrder - 1;
                dust.enabled = false;
                _puffs[i].Sprite = dust;
            }
        }

        private void OnEnable() => _paint.Changed += OnPaint;
        private void OnDisable()
        {
            _paint.Changed -= OnPaint;
            foreach (var puff in _puffs)
                if (puff.Sprite != null)
                    puff.Sprite.enabled = false;
        }

        private void OnDestroy()
        {
            if (_pool != null)
                Destroy(_pool.gameObject);
        }

        private void OnPaint(Pigment color) => _flash = 1f;

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            Color tint = _palette.Light(_paint.Current);
            _body.color = _palette.Body(_paint.Current);
            _flash = Mathf.MoveTowards(_flash, 0f, dt / _paintFlashSeconds);
            tint.a = Mathf.Clamp01(_haloStrength + _flash);
            _halo.color = tint;
            _halo.transform.localScale = Vector3.one * (_haloSize * (1f + 0.48f * _flash));

            if (_motor.IsGrounded)
            {
                if (!_wasGrounded && _hasLanded)
                    for (int i = 0; i < _landingCount; i++)
                        Emit(i % 2 == 0 ? 1f : -1f, tint);

                _hasLanded = true;
                float speed = _motor.Velocity.x;
                if (Mathf.Abs(speed) > _minSpeed)
                {
                    _distance += Mathf.Abs(speed) * dt;
                    if (_distance >= _spacing)
                    {
                        Emit(-Mathf.Sign(speed), tint);
                        _distance %= _spacing;
                    }
                }
            }
            _wasGrounded = _motor.IsGrounded;

            for (int i = 0; i < _puffs.Length; i++)
            {
                ref Puff puff = ref _puffs[i];
                if (!puff.Sprite.enabled)
                    continue;
                puff.Life -= dt / _lifetime;
                if (puff.Life <= 0f)
                {
                    puff.Sprite.enabled = false;
                    continue;
                }
                Transform t = puff.Sprite.transform;
                t.position += puff.Velocity * dt;
                t.localScale = Vector3.one * (puff.Size * Mathf.Sqrt(puff.Life));
                puff.Tint.a = 0.82f * puff.Life;
                puff.Sprite.color = puff.Tint;
            }
        }

        private void Emit(float direction, Color tint)
        {
            ref Puff puff = ref _puffs[_next];
            _next = (_next + 1) % _puffs.Length;
            puff.Sprite.enabled = true;
            puff.Sprite.transform.position = transform.position + new Vector3(0.45f * direction, -0.44f);
            puff.Sprite.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-35f, 35f));
            puff.Life = 1f;
            puff.Tint = tint;
            puff.Size = _size * Random.Range(0.4f, 1.1f);
            puff.Velocity = new Vector3(direction * _drift * Random.Range(0.45f, 1.2f),
                _lift * Random.Range(0.3f, 1f));
        }
    }
}
