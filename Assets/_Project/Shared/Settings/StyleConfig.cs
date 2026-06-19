using UnityEngine;

namespace CoachChess.Settings
{
    /// <summary>
    /// Palette + paramètres visuels "Étherea" partagés par toutes les scènes.
    /// Asset cree via Create → CoachChess → Style Config.
    /// </summary>
    [CreateAssetMenu(menuName = "CoachChess/Style Config", fileName = "StyleConfig")]
    public class StyleConfig : ScriptableObject
    {
        [Header("Couleurs principales")]
        public Color deepBackground = new Color(0.039f, 0.055f, 0.078f, 1f); // #0A0E14
        public Color surface        = new Color(0.078f, 0.094f, 0.129f, 1f); // #141821
        public Color lineColor      = new Color(0.247f, 0.306f, 0.400f, 1f); // #3F4E66
        public Color textPrimary    = new Color(0.910f, 0.910f, 0.898f, 1f); // #E8E8E5
        public Color textSecondary  = new Color(0.541f, 0.565f, 0.600f, 1f); // #8A9099

        [Header("Pieces")]
        public Color whitePiece = new Color(0.831f, 0.694f, 0.478f, 1f); // #D4B17A
        public Color blackPiece = new Color(0.604f, 0.545f, 0.769f, 1f); // #9A8BC4

        [Header("Highlights")]
        public Color successGreen = new Color(0.486f, 0.698f, 0.447f, 1f); // #7CB272
        public Color alertRed     = new Color(0.839f, 0.482f, 0.431f, 1f); // #D67B6E
        public Color iceyCyan     = new Color(0.486f, 0.718f, 0.788f, 1f); // #7CB7C9
    }
}
