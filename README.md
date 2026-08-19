# KarlBanan Node Graph Kit

KarlBanan Node Graph Kit is a framwork for building node graph editors in Unity.

You define a graph asset and the node types that go in it. The kit provides the editor window, the canvas, connections, groups, selection, clipboard, a minimap and an inspector panel. It is game agnostic, so the same kit can back a dialogue editor, a skill tree, a quest graph, or anything else that is nodes and edges.

![Node Graph Kit](Documentation~/images/node-graph-kit-window.png)

## Features

- Generic `NodeGraphEditorWindow<TGraph>` that any graph type can reuse.
- Nodes stored as sub-assets of the graph asset.
- Typed ports with connection limits and type matching.
- Searchable node creation menu with keyboard navigation.
- Group nodes for organising the canvas, with resize and move-together behaviour.
- Box selection, multi-select drag, and in place renaming.
- Copy, paste and duplicate that preserve internal connections and group membership.
- Full undo and redo support.
- Minimap with click to navigate.
- Resizeable data panel showing the inspector for the current selection.
- Pan, zoom and optional grid snapping.
- Custom node visuals through `NodeDrawer`.
- Custom inspector panels through `NodePanel`.
- Per data type port colors.
- Runtime graph evaluation through `PortGraphRuntime`.

## Installation

### Install from Git URL

In Unity:

1. Open **Window > Package Manager**
2. Press **+**
3. Select **Install package from git URL**
4. Enter:

```txt
https://github.com/ClearKitten/com.karlbanan.nodegraphkit.git
```

## Requirements

- Unity 6000.0 or newer

## Getting Started

Three types are needed: a graph asset, at least one node type, and an editor window.

### 1. Graph Asset

```csharp
using KarlBanan.NodeGraphKit;

[NodeGraphDefinition("Dialogue Graph", "asset")]
public class DialogueGraphAsset : NodeGraphAsset {}
```

Add a menu item so the asset can be created. `NodeGraphAssetCreator` places it in the currently selected project folder.

```csharp
using KarlBanan.NodeGraphKit;
using UnityEditor;

public static class DialogueGraphMenu
{
    [MenuItem("Assets/Create/Dialouge/Dialouge Graph", false, 100)]
    private static void Create()
    {
        NodeGraphAssetCreator.CreateAsset<DialogueGraphAsset>("New Dialouge Graph", "asset");
    }
}
```

### 2. Node Types

Derive from `NodeAsset` and mark it with `[NodeMenu]` so it appears in the creation menu.

```csharp
using KarlBanan.NodeGraphKit;
using UnityEngine;

[NodeMenu("Dialogue/Line", typeof(DialogueGraphAsset))]
public class DialogueLineNode : NodeAsset
{
    [SerializeField, TextArea] private string line;
    [SerializeField] private string speaker;

    public string Line => line;
    public string Speaker => speaker;

    public override Vector2 DefaultEditorSize = new(200f, 100f);
    public override Color GetAccentColor() => new(0.3f, 0.6f, 0.9f);
    public override string GetPreviewText() => line;
}
```

Passing graph types to `[NodeMenu]` restricts where the node can be created. Omit them and the node appears in every graph.

`GetAccentColor` drives the selection outline and the minimap. `GetPreviewText` is draws under the title on the node body.

### 3. The Editor Window

```csharp
using KarlBanan.NodeGraphKit;

[NodeGraphEditor(typeof(DialogueGraphAsset))]
public class DialogueGraphEditorWindow : NodeGraphEditorWindow<DialogueGraphAsset> {}
```

That empty subclass is a complete editor. `[NodeGraphEditor]` links the window to the asset type, so double clicking a graph asset in the project opens it in the right window.

## Controls

| Action | Input |
| --- | --- |
| Create node | Right click on the canvas |
| Pan | Middle mouse drag |
| Zoom | Scroll wheel |
| Select | Left click |
| Add to selection | Shift or Ctrl click |
| Box select | Left drag on empty canvas |
| Move nodes | Left drag a selected node |
| Rename | F2, or click the title of a selected node |
| Copy / Paste | Ctrl+C / Ctrl+V |
| Duplicate | Ctrl+D |
| Delete | Delete |
| Navigate | Click the minimap |

Paste places nodes at the mouse position and keeps any connections that existed between the copied nodes.

![Node Creation Menu](Documentation~/images/node-creation-menu.png)

## Ports and Connections

Override `GetPortDefinitions` to give a node ports.

```csharp
public override IEnumerable<PortDefinition> GetPortDefinitions()
{
    yield return new PortDefinition("in", "In", PortDirection.Input, typeof(float), 1);
    yield return new PortDefinition("out", "Out", PortDirection.Output, typeof(float), -1);
}
```

The last argument is the connection limit:

- `-1` for unlimited
- `0` to disable the port
- any positive number for a capacity, where connecting beyond it removes the oldest connection

A connection is only created between an output and an input whose `DataType` match exactly. Ports are laid out down the left and right edges of the node, spaced evenly.

Click a connection so select it, then press Delete to remove it.

![Ports and Connections](Documentation~/images/ports-and-connections.png)

### Port Colors

Ports are colored by data type. defaults exist for `bool`, `int`, `float`, `string`, `Vector3`, `object`. Register your own by putting `[PortColor]` on any class, including an empty holder.

```csharp
using KarlBanan.NodeGraphKit;

[PortColor(typeof(DialogueLineNode), 0.3f, 0.6f, 0.9f)]
[PortColor(typeof(AudioClip), 0.6f, 0.4f, 0.85f)]
public static class DialoguePortColors {}
```

## Groups

Select nodes, right click, and choose **Create Group From Selection**. Groups are a built in node type that sizes itslef around its members, moves them with it, and can be resized by the handle in its corner.

Copying a group copies its contents, and deleting a group leaves its members in place.

![Groups](Documentation~/images/groups.png)

## The Data Panel

The panel on the left shows the serialized fields of the current selection, so nodes are edited without leaving the graph. Selecting several nodes of the same type edits them together. The panel is resizeable by dragging its edge.

By default it draws `displayName` plus whatever `DrawFields` is overriden to add. Provide a custom panel for a node type with `NodePanel`:

```csharp
using KarlBanan.NodeGraphKit;
using UnityEditor;

[NodePanel(typeof(DialogueLineNode))]
public class DialogueLinePanel : NodePanel
{
    protected override void DrawFields(SerializedObject serializedObject)
    {
        base.DrawFields(serializedObject);

        EditorGUILayout.PropertyField(serializedObject.FindProperty("speaker"));
        EditorGUILayout.PropertyField(serializedObject.FindProperty("line"));
    }
}
```

Panels are resolved up the inheritence chain, so a panel registered for a base node type applies to everything derived from it.

![Data Panel](Documentation~/images/data-panel.png)

## Custom Node Visuals

Override `NodeDrawer` and register it with `[NodeDrawer]` to change how a node type is painted. 

```csharp
using KarlBanan.NodeGraphKit;
using UnityEngine;

[NodeDrawer(typeof(DialogueLineNode))]
public class DialogueLineDrawer : NodeDrawer
{
    protected override Color NodeBackgroundColor => new(0.18f, 0.2f, 0.26f, 0.95f);

    protected override void DrawContent(NodeAsset node, Rect rect, float zoom)
    {
        base.DrawContent(node, rect, zoom);
        // Extra drawing here
    }
}
```

`GraphUtility` provides the drawing helpers built in drawers use, including rounded rects, outline, polygons, and `DrawScaledLabel` for text that scales correctly with zoom.

Drawers are also where port position, port shape, connection curves and resize handles are decided, so a node type can look and behave quite differently from the default without touching the window.

## Window Appearance

The window exposes protected colors that can be overriden:

```csharp
[NodeGraphEditor(typeof(DialogueGraphAsset))]
public class DialogueGraphEditorWindow : NodeGraphEditorWindow<DialogueGraphAsset>
{
    protected override Color WindowBackgroundColor => new(0.1f, 0.11f, 0.14f);
    protected override Color GridColor => new(1f, 1f, 1f, 0.03f);
    protected override Color SelectionBoxColor => new(0.4f, 0.8f, 1f);
}
```

`OnEnable`, `OnDisable` and `OnGUI` are all virtual, so extra stuff can be layered on top by calling the base implementation first.

## Runtime Evaluation

For graphs that compute values, override `Evaluate` on the node and pull input values through the callback:

```csharp
public override object Evaluate(string outputPortId, Func<string, object> readInputPort)
{
    if (outputPortId != "out") return null;

    float a = (float)(readInputPort("a") ?? 0f);
    float b = (float)(readInputPort("b") ?? 0f);

    return a + b;
}
```

Then ask for a port value at runtime:

```csharp
object result = PortGraphRuntime.EvaluatePort(graph, node, "out");
```

Evaluation walks backwards through connections and tracks visited ports, so a cycle returns null rather than stops.

The runtime assembly holds the assets, ports and evaluation only. Nothing in it references `UnityEditor`, so graphs can be read in a build.

## Notes

Nodes are stored as sub-assets of the graph asset, so a graph is a single file in the project. Deleting a node destroys the sub-asset.

`Undo` is wired through node creation, deletion, movement, resizing, renaming, connections and paste, and the window refreshes its views when undo or redo fires.

Each node keeps a `Guid`, assigned when it is created and reassigned on paste, which is what the clipboard uses to rebuild connections between copied nodes.

## License

MIT License. See [LICENSE.md](LICENSE.md).