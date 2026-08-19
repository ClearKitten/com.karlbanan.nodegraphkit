using System;
using UnityEngine;

namespace KarlBanan.NodeGraphKit
{
    public readonly struct PortDefinition
    {
        public readonly string Id;
        public readonly string Label;
        public readonly PortDirection Direction;
        public readonly Type DataType;

        public readonly int MaxConnections;

        public PortDefinition(string id, string label, PortDirection direction, Type dataType, int maxConnections)
        {
            Id = id;
            Label = label;
            Direction = direction;
            DataType = dataType;
            MaxConnections = maxConnections;
        }
    }
}
