Dialogue System (Node-Based Editor) – README
Overview

This is a node-based dialogue system for Unity that allows developers to create dialogue flows visually using a graph editor.

The system is split into three layers:

Editor → Node graph creation and editing
Data → Serialized graph and node data
Runtime → Execution of dialogue (UI, flow, text reveal)
Features
Node-Based Dialogue Creation

Create dialogue flows using connected nodes:

Start Node → Entry point (only one allowed)
Dialogue Node (Input) → Displays text
Delay Node → Waits for a duration
Choice Node → Presents multiple player options
Event Node → Triggers an event by ID
End Node → Ends the dialogue
Text Reveal System

Each Dialogue Node supports:

Instant display
Letter-by-letter
Word-by-word

With adjustable speed per node.

Graph Validation

Before saving, the system checks:

Start node exists (only one)
At least one End node
All nodes are connected properly
No missing links
Choice nodes have valid connections
Event nodes have valid IDs
All nodes are reachable from Start
Editor Usage
Opening the Graph
Menu: Tools → Dialogue Graph
Double-click a DialogueGraph asset
Creating Nodes

Right-click in the graph:

Create → Start Node (only one allowed)
Create → Dialogue Node
Create → Delay Node
Create → Choice Node
Create → Event Node
Create → End Node

Nodes are created at the mouse position.

Connecting Nodes
Drag from an output port → input port
Connections define flow direction
Selecting Nodes
Click node → selects it
Inspector shows editable data
Moving Nodes
Drag nodes freely in the graph
Position is saved automatically
Deleting Nodes
Select node → press Delete

Important:

❌ Start Node cannot be deleted
Copy & Paste
Copy Node
Shortcut: Ctrl + C / Cmd + C
Or: Right-click → Edit → Copy Node

Restrictions:

❌ Start Node cannot be copied
Paste Node
Shortcut: Ctrl + V / Cmd + V
Or: Right-click → Edit → Paste Node

Behavior:

Creates a duplicate of the node
Copies all settings (text, delay, choices, etc.)
Does NOT copy connections
Pasted node appears slightly offset
Undo / Redo
Undo
Ctrl + Z / Cmd + Z
Redo
Ctrl + Y / Cmd + Shift + Z

Supports:

Node creation
Node deletion
Node movement
Connection creation/removal

The graph automatically refreshes after undo/redo.

Saving
Save Graph
Click Save button in toolbar
Auto Validation

On save:

Validation runs automatically
If issues are found → warning popup appears

Options:

Save anyway
Cancel
Dialogue Node Details
Dialogue Node (Input)
Text content
Reveal mode (Instant / Letter / Word)
Reveal speed
Wait for input (true/false)
Delay Node
Wait time in seconds
Choice Node
Multiple choices
Each choice must be connected
Each choice has its own output port
Event Node
String-based Event ID
Used to trigger external systems
Runtime Concept (High-Level)

The runtime system processes the graph like this:

Start at Start Node
Follow connections
Execute node behavior:
Dialogue → show text
Delay → wait
Choice → wait for player input
Event → trigger event
Continue until End Node
Known Limitations (Current Version)
No multi-node copy/paste
No edge rerouting (visual knots)
No undo for text field edits (Unity limitation)
Connections are not copied when duplicating nodes


This tool provides:

A clean, modular node-based dialogue workflow
Strong separation between editor, data, and runtime
Flexible dialogue execution with choices, delays, and events

It is designed to be:

Easy to extend
Easy to integrate
Developer-friendly