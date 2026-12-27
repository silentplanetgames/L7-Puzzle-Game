using UnityEngine;

namespace L7
{
    // Small, read-only overlay. No input routing or canvas setup required.
    public sealed class TutorialHud : MonoBehaviour
    {
        [SerializeField] private LevelExit _exit;
        [SerializeField] private ScooterPaint _scooter;
        [SerializeField] private ScooterInput _input;
        [SerializeField] private PaintPad _greenPad;
        [SerializeField] private Palette _palette;
        [SerializeField] private Font _font;
        [SerializeField] private Texture2D _logo;
        [SerializeField] private bool _showControls = true;
        [SerializeField, Range(0.7f, 1.4f)] private float _hintScale = 1f;
        [SerializeField] private string _levelTitle = "01    /    FIRST LIGHT";
        [SerializeField] private string _firstFit = "Move into the empty square.";
        [SerializeField] private string _paintGreen = "Step on the green pad to change color.";
        [SerializeField] private string _missedPad = "Go left and step on the green pad.";
        [SerializeField] private string _greenFit = "Find the matching green square.";
        [SerializeField] private string _wash = "Jump onto the ledge, then drop to the white pad.";
        [SerializeField] private string _lastFit = "Jump back onto the step and fill the white square.";
        [SerializeField] private string _finish = "Follow the light through the last door.";

        private GUIStyle _label;

        private string Hint()
        {
            if (_exit.Complete)
                return "Level complete";
            if (!_exit.Socket(0).Solved)
                return _firstFit;
            if (!_exit.Socket(1).Solved)
            {
                if (_scooter.Current == _exit.Socket(1).Required)
                    return _greenFit;
                return _scooter.transform.position.x > _greenPad.transform.position.x ? _missedPad : _paintGreen;
            }
            if (!_exit.Socket(2).Solved)
                return _scooter.Current == _exit.Socket(2).Required ? _lastFit : _wash;
            return _finish;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            _label ??= new GUIStyle(GUI.skin.label)
            {
                font = _font,
                padding = new RectOffset(),
                alignment = TextAnchor.MiddleCenter
            };

            float scale = Mathf.Min(Screen.width / 900f, Screen.height / 720f);
            float width = Screen.width / scale;
            float height = Screen.height / scale;
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(36f, 31f, 43f, 43f), _logo);
            Label(new Rect(95f, 30f, 165f, 45f), _levelTitle, 16, Color.white, TextAnchor.MiddleLeft);

            for (int i = 0; i < _exit.Count; i++)
            {
                MatchSocket socket = _exit.Socket(i);
                float x = width - 55f - 32f * (_exit.Count - i - 1);
                GUI.color = _palette.Light(socket.Required);
                GUI.DrawTexture(new Rect(x, 43f, 18f, 18f), Texture2D.whiteTexture);
                if (!socket.Solved)
                {
                    GUI.color = new Color32(42, 53, 85, 255);
                    GUI.DrawTexture(new Rect(x + 2, 45f, 14f, 14f), Texture2D.whiteTexture);
                }
            }

            bool complete = _exit.Complete;
            GUI.color = Color.white;
            Label(new Rect(10f, height * 0.85f - 21f, width - 20f, 44f), Hint(),
                Mathf.RoundToInt((complete ? 32f : 23f) * _hintScale), Color.white);
            if (_showControls || complete)
            {
                string keys = _input.UsingGamepad
                    ? "STICK     Move             SOUTH     Jump             SELECT     Restart"
                    : "A  D     Move             SPACE     Jump             R     Restart";
                if (complete)
                    keys = _input.UsingGamepad ? "SELECT     Replay" : "R     Replay";
                Label(new Rect(10f, height * 0.91f - 16f, width - 20f, 32f),
                    keys, 15, new Color32(177, 193, 218, 255));
            }

            GUI.matrix = previousMatrix;
            GUI.color = previousColor;
        }

        private void Label(Rect rect, string text, int size, Color color,
            TextAnchor align = TextAnchor.MiddleCenter)
        {
            _label.alignment = align;
            _label.normal.textColor = color;
            _label.fontSize = size;
            GUI.Label(rect, text, _label);
        }
    }
}
