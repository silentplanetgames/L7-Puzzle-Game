using System;
using UnityEngine;

namespace L7
{
    [RequireComponent(typeof(Camera))]
    public sealed class TrailCamera : MonoBehaviour
    {
        [Serializable]
        private struct Layer
        {
            public Transform Artwork;
            [Range(0f, 1f), Tooltip("0 locks to the lens. 1 moves at world speed.")]
            public float Scroll;
        }

        [SerializeField] private Transform _target;
        [SerializeField, Min(0.01f)] private float _smoothTime = 0.17f;
        [SerializeField] private float _lookAhead = 2.1f;
        [SerializeField] private Vector2 _limits = new Vector2(5.75f, 44.75f);
        [SerializeField] private Layer[] _layers;

        private float _startX;
        private float _speed;
        private Vector3[] _origins;
        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _startX = transform.position.x;
            _origins = new Vector3[_layers.Length];
            for (int i = 0; i < _layers.Length; i++)
                _origins[i] = _layers[i].Artwork.position;
        }

        private void LateUpdate()
        {
            // Keep the starting character visible even in a narrow Game view.
            float height = 2f * _camera.orthographicSize;
            float halfWidth = height * _camera.aspect * 0.5f;
            float start = Mathf.Min(_limits.x, _target.position.x + halfWidth - 1.25f);
            float end = Mathf.Max(_limits.y, _target.position.x - halfWidth + 1.25f);
            float lead = Mathf.Min(_lookAhead, halfWidth * 0.35f);
            float desired = Mathf.Clamp(_target.position.x + lead, start, end);

            Vector3 position = transform.position;
            position.x = Mathf.SmoothDamp(position.x, desired, ref _speed, _smoothTime);
            transform.position = position;
            for (int i = 0; i < _layers.Length; i++)
            {
                float shift = (position.x - _startX) * (1f - _layers[i].Scroll);
                _layers[i].Artwork.position = _origins[i] + Vector3.right * shift;
            }
        }
    }
}
