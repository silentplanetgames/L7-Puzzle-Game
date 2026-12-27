using UnityEngine;

namespace L7
{
    [CreateAssetMenu(menuName = "L7/Palette")]
    public sealed class Palette : ScriptableObject
    {
        [Header("Body colors")]
        [SerializeField] private Color _white = Color.white;
        [SerializeField] private Color _forest = new Color32(42, 112, 83, 255);
        [Header("Light and outlines")]
        [SerializeField] private Color _whiteLight = new Color32(248, 245, 225, 255);
        [SerializeField] private Color _forestLight = new Color32(116, 207, 158, 255);

        public Color Body(Pigment color) => color == Pigment.Forest ? _forest : _white;
        public Color Light(Pigment color) => color == Pigment.Forest ? _forestLight : _whiteLight;
    }
}
