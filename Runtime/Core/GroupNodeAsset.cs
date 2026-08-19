using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public class GroupNodeAsset : NodeAsset
    {
        [SerializeField, TextArea(5, 8)] private string groupDescription;

        public override Color GetAccentColor() => new(0.55f, 0.55f, 0.6f);

        public override string GetPreviewText() => string.Empty;
    }
}
