using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace L7
{
    /// <summary>Samples the keyboard and current gamepad once per rendered frame.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ScooterMotor))]
    public sealed class ScooterInput : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.9f), Tooltip("Ignore small horizontal stick inputs after the Input System dead zone.")]
        private float _stickDeadZone = 0.18f;

        private ScooterMotor _motor;

        public bool UsingGamepad { get; private set; }

        private void Awake() => _motor = GetComponent<ScooterMotor>();

        private void OnDisable()
        {
            if (_motor != null)
                _motor.SetMove(0f);
        }

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            Gamepad pad = Gamepad.current;
            if ((keys != null && keys.rKey.wasPressedThisFrame) ||
                (pad != null && pad.selectButton.wasPressedThisFrame))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }

            float move = 0f;
            bool jump = false;
            if (keys != null)
            {
                if (keys.aKey.isPressed || keys.leftArrowKey.isPressed)
                    move -= 1f;
                if (keys.dKey.isPressed || keys.rightArrowKey.isPressed)
                    move += 1f;
                jump = keys.spaceKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame ||
                       keys.upArrowKey.wasPressedThisFrame;
            }

            bool keyboardActive = move != 0f || jump;
            if (pad != null)
            {
                if (move == 0f)
                    move = pad.dpad.x.ReadValue();
                if (move == 0f)
                {
                    float stick = pad.leftStick.x.ReadValue();
                    move = Mathf.Sign(stick) * Mathf.InverseLerp(_stickDeadZone, 1f, Mathf.Abs(stick));
                }
                jump |= pad.buttonSouth.wasPressedThisFrame;
            }

            if (keyboardActive || pad == null)
                UsingGamepad = false;
            else if (move != 0f || jump || keys == null)
                UsingGamepad = true;

            _motor.SetMove(move);
            if (jump)
                _motor.RequestJump();
        }
    }
}
