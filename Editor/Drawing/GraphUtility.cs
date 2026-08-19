using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public static class GraphUtility
    {
        public static void DrawWindowBackground(Rect windowRect, Color color)
        {
            EditorGUI.DrawRect(new(0f, 0f, windowRect.width, windowRect.height), color);
        }

        public static void DrawOutline(Rect rect, Color color, float thickness)
        {
            EditorGUI.DrawRect(new(rect.x, rect.y, rect.width, thickness), color);
            EditorGUI.DrawRect(new(rect.x, rect.yMax - thickness, rect.width, thickness), color);
            EditorGUI.DrawRect(new(rect.x, rect.y, thickness, rect.height), color);
            EditorGUI.DrawRect(new(rect.xMax - thickness, rect.y, thickness, rect.height), color);
        }

        public static void DrawGrid(Rect rect, Vector2 panOffset, float zoom, float gridSpacing, Color gridColor)
        {
            Handles.BeginGUI();
            Handles.color = gridColor;

            float scaledGridSpacing = gridSpacing * zoom;

            if(scaledGridSpacing < 4f)
            {
                Handles.color = Color.white;
                Handles.EndGUI();
                return;
            }

            float xOffset = panOffset.x % scaledGridSpacing;
            float yOffset = panOffset.y % scaledGridSpacing;

            for(float x = rect.x + xOffset; x < rect.xMax; x += scaledGridSpacing)
            {
                Handles.DrawLine(new(x, rect.y), new(x, rect.yMax));
            }

            for(float y = rect.y + yOffset; y < rect.yMax; y += scaledGridSpacing)
            {
                Handles.DrawLine(new(rect.x, y), new(rect.xMax, y));
            }

            Handles.color = Color.white;
            Handles.EndGUI();
        }

        public static Rect AddPadding(Rect rect, float padding)
        {
            return new(rect.x + padding, rect.y + padding, rect.width - padding * 2f, rect.height - padding * 2f);
        }

        public static void DrawSelectionRect(Rect rect, Color accentColor)
        {
            Color fill = accentColor;
            fill.a = 0.12f;

            Color outline = accentColor;
            outline.a = 0.85f;

            EditorGUI.DrawRect(rect, fill);
            DrawOutline(rect, outline, 1f);
        }

        public static void DrawRoundedRect(Rect rect, float radius, Color color)
        {
            radius = Mathf.Min(radius, rect.width * 0.5f, rect.height * 0.5f);

            const int segmentsPerCorner = 6;
            List<Vector3> points = new();

            void AddCornerArc(Vector2 center, float startAngle)
            {
                for(int i = 0; i <= segmentsPerCorner; i++)
                {
                    float angle = (startAngle + (i / (float)segmentsPerCorner) * 90f) * Mathf.Deg2Rad;
                    points.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
                }
            }

            AddCornerArc(new(rect.xMax - radius, rect.y + radius), 270f);
            AddCornerArc(new(rect.xMax - radius, rect.yMax - radius), 0f);
            AddCornerArc(new(rect.x + radius, rect.yMax - radius), 90f);
            AddCornerArc(new(rect.x + radius, rect.y + radius), 180f);

            Handles.color = color;
            Handles.DrawAAConvexPolygon(points.ToArray());
            Handles.color = Color.white;
        }

        public static void DrawRoundedRectOutline(Rect rect, float radius, Color color, float thickness)
        {
            radius = Mathf.Min(radius, rect.width * 0.5f, rect.height * 0.5f);

            const int segmentsPerCorner = 8;
            List<Vector3> points = new();

            void AddCornerArc(Vector2 center, float startAngle)
            {
                for (int i = 0; i <= segmentsPerCorner; i++)
                {
                    float angle = (startAngle + (i / (float)segmentsPerCorner) * 90f) * Mathf.Deg2Rad;
                    points.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
                }
            }

            AddCornerArc(new(rect.xMax - radius, rect.y + radius), 270f);
            AddCornerArc(new(rect.xMax - radius, rect.yMax - radius), 0f);
            AddCornerArc(new(rect.x + radius, rect.yMax - radius), 90f);
            AddCornerArc(new(rect.x + radius, rect.y + radius), 180f);

            points.Add(points[0]); 

            Handles.color = color;
            Handles.DrawAAPolyLine(thickness, points.ToArray());
            Handles.color = Color.white;
        }

        public static void DrawRegularPolygon(Rect rect, int sides, float rotationDegrees, Color color)
        {
            Handles.color = color;
            Handles.DrawAAConvexPolygon(GetPolygonPoints(rect, sides, rotationDegrees, false).ToArray());
            Handles.color = Color.white;
        }

        public static void DrawRegularPolygonOutline(Rect rect, int sides, float rotationDegrees, Color color, float thickness)
        {
            Handles.color = color;
            Handles.DrawAAPolyLine(GetPolygonPoints(rect, sides, rotationDegrees, true).ToArray());
            Handles.color = Color.white;
        }

        private static List<Vector3> GetPolygonPoints(Rect rect, int sides, float rotationDegrees, bool closeLoop)
        {
            Vector2 center = rect.center;
            float radiusX = rect.width * 0.5f;
            float radiusY = rect.height * 0.5f;

            int count = closeLoop ? sides + 1 : sides;

            List<Vector3> points = new();

            for(int i = 0; i < count; i++)
            {
                float angle = (rotationDegrees + (i % sides) * 360 / sides) * Mathf.Deg2Rad;
                points.Add(center + new Vector2(Mathf.Cos(angle) * radiusX, Mathf.Sin(angle) * radiusY));
            }
            return points;
        }

        public static void DrawScaledLabel(Rect screenRect, string text, GUIStyle style, float zoom)
        {
            if (Mathf.Approximately(zoom, 1f))
            {
                GUI.Label(screenRect, text, style);
                return;
            }

            Matrix4x4 previousMatrix = GUI.matrix;
            Vector2 pivot = screenRect.position;

            GUIUtility.ScaleAroundPivot(Vector2.one * zoom, pivot);
            GUI.Label(new(pivot.x, pivot.y, screenRect.width / zoom, screenRect.height / zoom), text, style);

            GUI.matrix = previousMatrix;
        }

        public static string DrawScaledTextField(Rect screenRect, string text, GUIStyle style, float zoom)
        {
            if(Mathf.Approximately(zoom, 1f))
            {
                return EditorGUI.TextField(screenRect, text, style);
            }

            Matrix4x4 previousMatrix = GUI.matrix;
            Vector2 pivot = screenRect.position;

            GUIUtility.ScaleAroundPivot(Vector2.one * zoom, pivot);
            string result = EditorGUI.TextField(new(pivot.x, pivot.y, screenRect.width / zoom, screenRect.height / zoom), text, style);

            GUI.matrix = previousMatrix;
            return result;
        }
    }
}
