using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class NodeCreationMenu : PopupWindowContent
    {
        public readonly struct Entry
        {
            public readonly string Label;
            public readonly Action OnSelect;

            public Entry(string label, Action onSelect)
            {
                Label = label;
                OnSelect = onSelect;
            }
        }

        private readonly List<Entry> allEntries;
        private List<Entry> filteredEntries;

        private string searchText = "";
        private Vector2 scrollPosition;
        private int highlightedIndex;
        private bool focusSearchField = true;

        private const float WIDTH = 260f;
        private const float HEIGHT = 320f;
        private const float ROW_HEIGHT = 22f;

        public NodeCreationMenu(List<Entry> entries)
        {
            allEntries = entries;
            filteredEntries = entries;
        }

        public override Vector2 GetWindowSize() => new(WIDTH, HEIGHT);

        public override void OnOpen()
        {
            focusSearchField = true;
        }

        public override void OnGUI(Rect rect)
        {
            HandleKeyboardNavigation();

            GUI.SetNextControlName("NodeSearchField");
            EditorGUI.BeginChangeCheck();
            string newSearch = EditorGUI.TextField(new(6f, 6f, rect.width - 12f, 20f), searchText, EditorStyles.toolbarSearchField);
            if (EditorGUI.EndChangeCheck())
            {
                searchText = newSearch;
                RefreshFilter();
            }

            if (focusSearchField)
            {
                EditorGUI.FocusTextInControl("NodeSearchField");
                focusSearchField = false;
            }

            Rect listRect = new(0f, 32f, rect.width, rect.height - 32f);
            GUILayout.BeginArea(listRect);
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            if (filteredEntries.Count == 0)
            {
                EditorGUILayout.LabelField("No matching nodes", GraphStyles.MutedLabelStyle);
            }
            else
            {
                for (int i = 0; i < filteredEntries.Count; i++) DrawEntry(i);
            }

            EditorGUILayout.EndScrollView();
            GUILayout.EndArea();

            editorWindow.Repaint();
        }

        private void DrawEntry(int index)
        {
            Entry entry = filteredEntries[index];

            Rect rowRect = GUILayoutUtility.GetRect(0f, ROW_HEIGHT, GUILayout.ExpandWidth(true));
            bool hovered = rowRect.Contains(Event.current.mousePosition);
            bool highlighted = index == highlightedIndex;

            if (highlighted) EditorGUI.DrawRect(rowRect, new(GraphStyles.SelectedAccent.r, GraphStyles.SelectedAccent.g, GraphStyles.SelectedAccent.b, 0.35f));
            else if (hovered) EditorGUI.DrawRect(rowRect, new(1f, 1f, 1f, 0.06f));

            GUI.Label(new(rowRect.x + 8f, rowRect.y, rowRect.width - 8f, rowRect.height), entry.Label, GraphStyles.NodeTitleStyle);

            if (Event.current.type == EventType.MouseDown && hovered)
            {
                SelectEntry(index);
                Event.current.Use();
            }
        }

        private void HandleKeyboardNavigation()
        {
            Event e = Event.current;
            if (e.type != EventType.KeyDown) return;

            if (e.keyCode == KeyCode.DownArrow)
            {
                highlightedIndex = Mathf.Min(highlightedIndex + 1, filteredEntries.Count - 1);
                e.Use();
            }
            else if (e.keyCode == KeyCode.UpArrow)
            {
                highlightedIndex = Mathf.Max(highlightedIndex - 1, 0);
                e.Use();
            }
            else if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter)
            {
                if (filteredEntries.Count > 0) SelectEntry(highlightedIndex);
                e.Use();
            }
            else if (e.keyCode == KeyCode.Escape)
            {
                editorWindow.Close();
                e.Use();
            }
        }

        private void SelectEntry(int index)
        {
            if (index < 0 || index >= filteredEntries.Count) return;

            filteredEntries[index].OnSelect?.Invoke();
            editorWindow.Close();
        }

        private void RefreshFilter()
        {
            if (string.IsNullOrEmpty(searchText))
            {
                filteredEntries = allEntries;
            }
            else
            {
                filteredEntries = new();
                foreach (Entry entry in allEntries)
                {
                    if (entry.Label.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0) filteredEntries.Add(entry);
                }
            }

            highlightedIndex = 0;
        }
    }
}
