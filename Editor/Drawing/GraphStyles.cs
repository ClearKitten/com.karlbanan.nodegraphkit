using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class GraphStyles
    {
        public static readonly Color WindowBackground = new(0.145f, 0.145f, 0.16f, 1f);
        public static readonly Color PanelBackground = new(0.17f, 0.17f, 0.17f, 1f);

        public static readonly Color NodeBackground = new(0.21f, 0.21f, 0.23f, 1f);
        public static readonly Color NodeBackgroundHover = new(0.24f, 0.24f, 0.26f, 1f);
        public static readonly Color NodeBorder = new(0.31f, 0.31f, 0.34f, 1f);
        public static readonly Color SelectedAccent = new(1f, 0.36f, 0.4f, 1f);

        private static readonly Color TextPrimary = new(0.92f, 0.92f, 0.94f, 1f);
        private static readonly Color TextSecondary = new(0.75f, 0.75f, 0.79f, 1f);
        private static readonly Color TextMuted = new(0.56f, 0.56f, 0.6f, 1f);

        public static GUIStyle TitleStyle;
        public static GUIStyle SubTitleStyle;
        public static GUIStyle NodeTitleStyle;
        public static GUIStyle NodeTypeStyle;
        public static GUIStyle NodePreviewStyle;
        public static GUIStyle ButtonTextStyle;
        public static GUIStyle MutedLabelStyle;

        public static void Initialize()
        {
            if (TitleStyle != null) return;

            TitleStyle = new(EditorStyles.boldLabel) { fontSize = 15, normal = { textColor = TextPrimary } };
            SubTitleStyle = new(EditorStyles.miniLabel) { fontSize = 10, normal = { textColor = TextSecondary } };
            NodeTitleStyle = new(EditorStyles.boldLabel) { fontSize = 12, clipping = TextClipping.Clip, normal = { textColor = TextPrimary } };
            NodeTypeStyle = new(EditorStyles.miniBoldLabel) { fontSize = 10, normal = { textColor = TextSecondary } };
            NodePreviewStyle = new(EditorStyles.wordWrappedMiniLabel) { clipping = TextClipping.Clip, normal = { textColor = TextMuted } };
            ButtonTextStyle = new(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            MutedLabelStyle = new(EditorStyles.miniLabel) { normal = { textColor = TextMuted } };
        }

        public static GUIStyle GetZoomedStyle(GUIStyle baseStyle, float zoom, int minSize = 8, int maxSize = 20)
        {
            GUIStyle style = new(baseStyle);

            int originalSize = baseStyle.fontSize;
            if (originalSize <= 0) originalSize = 11;

            style.fontSize = Mathf.Clamp(Mathf.RoundToInt(originalSize * zoom), minSize, maxSize);
            return style;
        }
    }
}
