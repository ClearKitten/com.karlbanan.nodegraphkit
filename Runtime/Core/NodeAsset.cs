using System;
using System.Collections.Generic;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public abstract class NodeAsset : ScriptableObject
    {
        [SerializeField] private string guid;
        [SerializeField] private string displayName = "Node";
        [SerializeField] private Vector2 editorPosition;
        [SerializeField] private Vector2 editorSize = new(160f, 80f);
        [SerializeField] private List<PortEdge> portEdges = new();
        [SerializeField] private GroupNodeAsset parentGroup;

        public virtual Vector2 DefaultEditorSize => new(160f, 80f);

        public string Guid => guid;

        public IReadOnlyList<PortEdge> PortEdges => portEdges;

        public GroupNodeAsset ParentGroup => parentGroup;

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public Vector2 EditorPosition
        {
            get => editorPosition;
            set => editorPosition = value;
        }

        public Vector2 EditorSize
        {
            get => editorSize;
            set => editorSize = value;
        }

        public void EnsureGuid()
        {
            if (string.IsNullOrEmpty(guid)) guid = System.Guid.NewGuid().ToString();
        }

        public void ClearGuid() => guid = null;

        public virtual IEnumerable<PortDefinition> GetPortDefinitions()
        {
            yield break;
        }

        public void AddPortEdge(string fromPortId, NodeAsset toNode, string toPortId)
        {
            if (toNode == null || toNode == this) return;

            foreach (PortEdge existing in portEdges)
            {
                if (existing.FromPortId == fromPortId && existing.ToNode == toNode && existing.ToPortId == toPortId) return;
            }

            portEdges.Add(new(fromPortId, toNode, toPortId));
        }

        public void RemovePortEdge(PortEdge edge) => portEdges.Remove(edge);

        public void RemovePortEdgesTo(NodeAsset target)
        {
            if (target == null) return;
            portEdges.RemoveAll(edge => edge.ToNode == target);
        }

        public void ClearPortEdges() => portEdges.Clear();

        public void SetParentGroup(GroupNodeAsset group) => parentGroup = group;

        public void ClearParentGroup() => parentGroup = null;

        public virtual Color GetAccentColor() => new(0.5f, 0.5f, 0.5f);

        public virtual string GetPreviewText() => string.Empty;

        public virtual object Evaluate(string outputPortId, Func<string, object> readInputPort)
        {
            return null;
        }
    }
}
