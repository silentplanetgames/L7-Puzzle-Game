using UnityEngine;

namespace L7
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class LevelExit : MonoBehaviour
    {
        [SerializeField, Tooltip("Left to right. All squares must be solved before the exit accepts Scooter.")]
        private MatchSocket[] _sockets;

        public bool Complete { get; private set; }
        public int Count => _sockets.Length;
        public MatchSocket Socket(int index) => _sockets[index];

        public int SolvedCount
        {
            get
            {
                int count = 0;
                foreach (MatchSocket socket in _sockets)
                    if (socket.Solved)
                        count++;
                return count;
            }
        }

        private void OnTriggerEnter2D(Collider2D other) => Finish(other);
        private void OnTriggerStay2D(Collider2D other) => Finish(other);

        private void Finish(Collider2D other)
        {
            if (Complete || SolvedCount != Count || !other.TryGetComponent(out ScooterMotor motor) ||
                !motor.IsGrounded)
                return;

            Complete = true;
            motor.SetLocked(true);
        }
    }
}
