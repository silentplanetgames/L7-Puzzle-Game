using System;
using UnityEngine;

namespace L7
{
    [DisallowMultipleComponent]
    public sealed class ScooterPaint : MonoBehaviour
    {
        [SerializeField, Tooltip("Pigment restored by a scene restart.")]
        private Pigment _startingColor;

        public Pigment Current { get; private set; }
        public event Action<Pigment> Changed;

        private void Awake() => Current = _startingColor;

        public void Apply(Pigment color)
        {
            if (Current == color)
                return;

            Current = color;
            Changed?.Invoke(color);
        }
    }
}
