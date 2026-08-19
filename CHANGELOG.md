# Changelog

All notable changes to this package will be documented in this file.

## [1.0.0] - 2026-08-19

### Added

- Initial release of KarlBanan Node Graph Kit.

#### Graph and node assets

- Added `NodeGraphAsset` as the base class for graph assets, holding the node list.
- Added `NodeAsset` as the base class for nodes, with display name, editor positiom, editor size, port edges, parent group and a stable guid.
- Added `GroupNodeAsset` for grouping nodes on the canvas.
- Added `PortDefinition`, `PortDirection` and `PortEdge` for describing and storing connections.
- Added `PortGraphRuntime` for evaluating port values at runtime, with cycle protection.
- Added `NodeAsset.Evaluate` for node value computation.
- Added `GetAccentColor` and `GetPreviewText` overrides for per node type appearance.

#### Editor window

- Added `NodeGraphEditorWindow<TGraph>` as a reusable generic editor window.
- Added `INodeGraphEditorWindow` and `NodeGraphAssetOpener` so double clicking a graph asset opens the matching window.
- Added `NodeGraphEditorAttribute` for linking a window type to a graph asset type.
- Added `NodeGraphDefinitionAttribute` for describing a graph menu name and file extension.
- Added `NodeGraphAssetCreator` for creating graph assets in the selected project folder.
- Added `GraphEditorContext` for shared editor state.
- Added `GenericNodeView` for screen space node rects.
- Added pan, zoom, and optional grid snapping.
- Added a graph name and node count readout.

#### Nodes and interaction

- Added `NodeCreationMenu`, a searchable node creation popup with keyboard navigation.
- Added `NodeMenuAttribute` and `NodeTypeRegistry` for registering creatable node types per graph type.
- Added `NodeSelectionController` for click selection, additive selection, box selection, multi node dragging and group resizing.
- Added `NodeRenameController` for in place renaming through F2 or a title click, commited with Enter and cancelled with Escape.
- Added `PortConnectionController` for dragging connections, connection selection, and deletion.
- Added connection validation by matching port data types.
- Added port connection limits with unlimited, disabled, and fixed capacity modes, replaces the oldest connection when a capacity is exceeded.
- Added `NodeGraphClipboard` with copy, paste at mouse position and duplicate, preserving internal connections and group memberships.
- Added `NodeGraphAssetUtility.DeleteNode` for removing nodes and clearing group references.
- Added undo support across creation, deletion, movement, resizing, renaming, connections and paste.

#### Groups

- Added Create Group From Selection to the node creation menu.
- Added group sizing around member bounds, moving members with the group, and corner resizing.
- Added `GroupNodeDrawer` and `GroupNodePanel` for group visuals and the group description field.
- Added layered drawing so groups render behind normal nodes.

#### Drawing and customization

- Added `NodeDrawer` and `NodeDrawerAttribute` with `NodeDrawerRegistry` for custom node visuals, port placement, port shapes and connection curves.
- Added `NodePanel` and `NodePanelAttribute` with `NodePanelRegistry` for custom data panels, resolved up the inheritance chain.
- Added `PortColorAttribute` and `PortColorRegistry` for per data type port colors.
- Added `DefaultPortColors` with defaults for `bool`, `int`, `float`, `string`, `Vector3` and `object`.
- Added `GraphStyles` with grid, outline, rounded rect, polygon and zoom aware label and text field drawing.
- Added `NodeGeometryUtility` for grid snapping and selection bounds.
- Added overridable window colors for background, grid, panel, panel border and selection box.

#### Panels and navigation

- Added `NodeDataPanelDrawer`, a resizeable side panel showing the inspector for the current selection.
- Added multi node editing in the panel for nodes of the same type.
- Added `GraphMinimap` with node rendering, a viewport indicator and click to navigate.