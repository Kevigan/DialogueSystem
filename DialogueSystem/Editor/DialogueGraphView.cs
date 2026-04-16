using System;
using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Data.Nodes;
using DialogueSystem.Editor.Nodes;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Graph
{
    public class DialogueGraphView : GraphView
    {
        private DialogueNodeData _lastSelectedNode;
        private readonly List<DialogueNodeData> _copiedNodeData = new();
        private bool _isUndoRedoRefresh;

        public Action OnGraphModified;
        public Action OnUndoRedoRequested;

        public DialogueGraphView()
        {
            SetupZoom(ContentZoomer.DefaultMinScale, ContentZoomer.DefaultMaxScale);

            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());

            Insert(0, CreateGridBackground());

            style.flexGrow = 1;
            focusable = true;

            graphViewChanged += OnGraphViewChanged;
            EditorApplication.update += OnEditorUpdate;
            Undo.undoRedoPerformed += OnUndoRedoPerformed;

            RegisterCallback<KeyDownEvent>(OnKeyDown);
            RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
            RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        private bool HasStartNode()
        {
            return nodes.ToList().OfType<StartNodeView>().Any();
        }

        private GridBackground CreateGridBackground()
        {
            GridBackground gridBackground = new GridBackground();
            gridBackground.StretchToParentSize();
            return gridBackground;
        }

        public override void BuildContextualMenu(ContextualMenuPopulateEvent evt)
        {
            Vector2 mousePosition = this.ChangeCoordinatesTo(
                contentViewContainer,
                evt.localMousePosition);

            bool hasStartNode = HasStartNode();

            evt.menu.AppendAction(
                "Create/Start Node",
                _ => CreateStartNode(mousePosition),
                _ => hasStartNode ? DropdownMenuAction.Status.Disabled : DropdownMenuAction.Status.Normal);

            evt.menu.AppendAction(
                "Create/Dialogue Node",
                _ => CreateInputNode(mousePosition));

            evt.menu.AppendAction(
                "Create/Delay Node",
                _ => CreateDelayNode(mousePosition));

            evt.menu.AppendAction(
                "Create/Choice Node",
                _ => CreateChoiceNode(mousePosition));

            evt.menu.AppendAction(
                "Create/Event Node",
                _ => CreateEventNode(mousePosition));

            evt.menu.AppendAction(
                "Create/End Node",
                _ => CreateEndNode(mousePosition));

            evt.menu.AppendSeparator();

            bool hasCopyableSelection = GetSelectedNodeViews()
                .Any(node => node.NodeData != null && node.NodeData is not StartNodeData);

            evt.menu.AppendAction(
                "Edit/Copy Node(s)",
                _ => CopySelectedNodes(),
                _ => hasCopyableSelection ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);

            evt.menu.AppendAction(
                "Edit/Paste Node(s)",
                _ => PasteNodes(mousePosition),
                _ => _copiedNodeData.Count > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled);

            base.BuildContextualMenu(evt);
        }

        private void CreateStartNode(Vector2 position)
        {
            if (HasStartNode())
            {
                Debug.LogWarning("Only one Start node is allowed.");
                return;
            }

            StartNodeData nodeData = ScriptableObject.CreateInstance<StartNodeData>();
            nodeData.name = "Start Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create Start Node");

            CreateNode(new StartNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateInputNode(Vector2 position)
        {
            InputNodeData nodeData = ScriptableObject.CreateInstance<InputNodeData>();
            nodeData.name = "Dialogue Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create Dialogue Node");

            CreateNode(new InputNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateDelayNode(Vector2 position)
        {
            DelayNodeData nodeData = ScriptableObject.CreateInstance<DelayNodeData>();
            nodeData.name = "Delay Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create Delay Node");

            CreateNode(new DelayNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateChoiceNode(Vector2 position)
        {
            ChoiceNodeData nodeData = ScriptableObject.CreateInstance<ChoiceNodeData>();
            nodeData.name = "Choice Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create Choice Node");

            CreateNode(new ChoiceNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateEventNode(Vector2 position)
        {
            DialogueEventNodeData nodeData = ScriptableObject.CreateInstance<DialogueEventNodeData>();
            nodeData.name = "Event Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create Event Node");

            CreateNode(new DialogueEventNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateEndNode(Vector2 position)
        {
            EndNodeData nodeData = ScriptableObject.CreateInstance<EndNodeData>();
            nodeData.name = "End Node";
            nodeData.Initialize(position);

            Undo.RegisterCreatedObjectUndo(nodeData, "Create End Node");

            CreateNode(new EndNodeView(nodeData));
            OnGraphModified?.Invoke();
        }

        private void CreateNode(DialogueNodeView nodeView)
        {
            AddElement(nodeView);
        }

        public DialogueNodeView CreateNodeViewFromData(DialogueNodeData nodeData)
        {
            return nodeData switch
            {
                StartNodeData startNodeData => new StartNodeView(startNodeData),
                InputNodeData inputNodeData => new InputNodeView(inputNodeData),
                DelayNodeData delayNodeData => new DelayNodeView(delayNodeData),
                ChoiceNodeData choiceNodeData => new ChoiceNodeView(choiceNodeData),
                DialogueEventNodeData eventNodeData => new DialogueEventNodeView(eventNodeData),
                EndNodeData endNodeData => new EndNodeView(endNodeData),
                _ => null
            };
        }

        public void ClearGraph()
        {
            foreach (GraphElement element in graphElements.ToList())
            {
                if (element is GridBackground)
                    continue;

                RemoveElement(element);
            }
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            List<Port> compatiblePorts = new List<Port>();

            ports.ForEach(port =>
            {
                if (startPort == port)
                    return;

                if (startPort.node == port.node)
                    return;

                if (startPort.direction == port.direction)
                    return;

                compatiblePorts.Add(port);
            });

            return compatiblePorts;
        }

        public void RefreshNodeView(DialogueNodeData nodeData)
        {
            foreach (var element in nodes)
            {
                if (element is DialogueNodeView nodeView && nodeView.NodeData == nodeData)
                {
                    nodeView.RefreshView();
                    nodeView.ApplyNodeStyling();
                    break;
                }
            }
        }

        private GraphViewChange OnGraphViewChanged(GraphViewChange change)
        {
            if (_isUndoRedoRefresh)
                return change;

            if (change.elementsToRemove != null && change.elementsToRemove.Count > 0)
            {
                List<GraphElement> filteredElements = new List<GraphElement>();

                foreach (GraphElement element in change.elementsToRemove)
                {
                    if (element is StartNodeView)
                    {
                        Debug.LogWarning("Start node cannot be deleted.");
                        continue;
                    }

                    filteredElements.Add(element);

                    if (element is DialogueNodeView nodeView && nodeView.NodeData != null)
                    {
                        Undo.DestroyObjectImmediate(nodeView.NodeData);
                    }
                    else if (element is Edge edge &&
                             edge.output?.node is DialogueNodeView outputNodeView &&
                             outputNodeView.NodeData != null)
                    {
                        Undo.RecordObject(outputNodeView.NodeData, "Remove Dialogue Connection");
                    }
                }

                change.elementsToRemove = filteredElements;
            }

            if (change.edgesToCreate != null && change.edgesToCreate.Count > 0)
            {
                foreach (Edge edge in change.edgesToCreate)
                {
                    if (edge.output?.node is DialogueNodeView outputNodeView &&
                        outputNodeView.NodeData != null)
                    {
                        Undo.RecordObject(outputNodeView.NodeData, "Create Dialogue Connection");
                    }
                }
            }

            bool hasChanges =
                (change.elementsToRemove != null && change.elementsToRemove.Count > 0) ||
                (change.edgesToCreate != null && change.edgesToCreate.Count > 0) ||
                (change.movedElements != null && change.movedElements.Count > 0);

            if (hasChanges)
            {
                OnGraphModified?.Invoke();
            }

            return change;
        }

        private void OnEditorUpdate()
        {
            if (Selection.activeObject is DialogueNodeData nodeData)
            {
                if (_lastSelectedNode != nodeData)
                {
                    _lastSelectedNode = nodeData;
                }

                RefreshNodeView(nodeData);
            }
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            bool isCopy = (evt.ctrlKey || evt.commandKey) && evt.keyCode == KeyCode.C;
            bool isPaste = (evt.ctrlKey || evt.commandKey) && evt.keyCode == KeyCode.V;

            if (isCopy)
            {
                CopySelectedNodes();
                evt.StopImmediatePropagation();
            }
            else if (isPaste)
            {
                Vector2 pastePosition = GetPastePosition();
                PasteNodes(pastePosition);
                evt.StopImmediatePropagation();
            }
        }

        private List<DialogueNodeView> GetSelectedNodeViews()
        {
            return selection?
                .OfType<DialogueNodeView>()
                .ToList() ?? new List<DialogueNodeView>();
        }

        private void CopySelectedNodes()
        {
            _copiedNodeData.Clear();

            List<DialogueNodeView> selectedNodes = GetSelectedNodeViews();

            foreach (DialogueNodeView nodeView in selectedNodes)
            {
                if (nodeView.NodeData == null)
                    continue;

                if (nodeView.NodeData is StartNodeData)
                    continue;

                _copiedNodeData.Add(nodeView.NodeData);
            }

            if (_copiedNodeData.Count == 0)
            {
                Debug.LogWarning("No copyable nodes selected.");
            }
        }

        private void PasteNodes(Vector2 targetPosition)
        {
            if (_copiedNodeData.Count == 0)
                return;

            Vector2 sourceAnchor = GetCopiedNodesTopLeft();
            Vector2 offset = targetPosition - sourceAnchor;

            Dictionary<string, DialogueNodeData> sourceToCopyData = new();
            Dictionary<string, DialogueNodeView> sourceToCopyView = new();

            List<DialogueNodeView> createdViews = new();

            foreach (DialogueNodeData sourceNode in _copiedNodeData)
            {
                Vector2 pastedPosition = sourceNode.Position + offset;
                DialogueNodeData newNodeData = DuplicateNodeData(sourceNode, pastedPosition);

                if (newNodeData == null)
                    continue;

                Undo.RegisterCreatedObjectUndo(newNodeData, "Paste Dialogue Node(s)");

                DialogueNodeView newNodeView = CreateNodeViewFromData(newNodeData);

                if (newNodeView == null)
                    continue;

                AddElement(newNodeView);

                sourceToCopyData[sourceNode.Guid] = newNodeData;
                sourceToCopyView[sourceNode.Guid] = newNodeView;
                createdViews.Add(newNodeView);
            }

            foreach (DialogueNodeData sourceNode in _copiedNodeData)
            {
                if (!sourceToCopyView.TryGetValue(sourceNode.Guid, out DialogueNodeView fromView))
                    continue;

                foreach (DialogueNodeLink link in sourceNode.OutputLinks)
                {
                    if (link == null || string.IsNullOrWhiteSpace(link.TargetNodeGuid))
                        continue;

                    if (!sourceToCopyView.TryGetValue(link.TargetNodeGuid, out DialogueNodeView toView))
                        continue;

                    Port outputPort = GetOutputPortByName(fromView, link.PortName);
                    Port inputPort = GetFirstInputPort(toView);

                    if (outputPort == null || inputPort == null)
                        continue;

                    Edge edge = outputPort.ConnectTo(inputPort);
                    AddElement(edge);
                }
            }

            ClearSelection();

            foreach (DialogueNodeView view in createdViews)
            {
                AddToSelection(view);
            }

            OnGraphModified?.Invoke();
        }

        private Vector2 GetCopiedNodesTopLeft()
        {
            float minX = float.MaxValue;
            float minY = float.MaxValue;

            foreach (DialogueNodeData nodeData in _copiedNodeData)
            {
                if (nodeData == null)
                    continue;

                if (nodeData.Position.x < minX)
                    minX = nodeData.Position.x;

                if (nodeData.Position.y < minY)
                    minY = nodeData.Position.y;
            }

            if (minX == float.MaxValue || minY == float.MaxValue)
                return Vector2.zero;

            return new Vector2(minX, minY);
        }

        private Vector2 GetPastePosition()
        {
            List<DialogueNodeView> selectedNodes = GetSelectedNodeViews();

            if (selectedNodes.Count > 0)
            {
                float minX = selectedNodes.Min(node => node.NodeData.Position.x);
                float minY = selectedNodes.Min(node => node.NodeData.Position.y);
                return new Vector2(minX + 40f, minY + 40f);
            }

            if (_copiedNodeData.Count > 0)
            {
                return GetCopiedNodesTopLeft() + new Vector2(40f, 40f);
            }

            return Vector2.zero;
        }

        private DialogueNodeData DuplicateNodeData(DialogueNodeData source, Vector2 position)
        {
            switch (source)
            {
                case InputNodeData inputSource:
                    {
                        InputNodeData copy = ScriptableObject.CreateInstance<InputNodeData>();
                        copy.name = inputSource.name;
                        copy.Initialize(position);
                        copy.NodeColor = inputSource.NodeColor;
                        copy.DialogueText = inputSource.DialogueText;
                        copy.RevealMode = inputSource.RevealMode;
                        copy.RevealSpeed = inputSource.RevealSpeed;
                        copy.WaitForInput = inputSource.WaitForInput;
                        return copy;
                    }

                case DelayNodeData delaySource:
                    {
                        DelayNodeData copy = ScriptableObject.CreateInstance<DelayNodeData>();
                        copy.name = delaySource.name;
                        copy.Initialize(position);
                        copy.NodeColor = delaySource.NodeColor;
                        copy.DelaySeconds = delaySource.DelaySeconds;
                        return copy;
                    }

                case ChoiceNodeData choiceSource:
                    {
                        ChoiceNodeData copy = ScriptableObject.CreateInstance<ChoiceNodeData>();
                        copy.name = choiceSource.name;
                        copy.Initialize(position);
                        copy.NodeColor = choiceSource.NodeColor;

                        copy.Choices.Clear();

                        if (choiceSource.Choices != null)
                        {
                            foreach (DialogueChoice sourceChoice in choiceSource.Choices)
                            {
                                copy.Choices.Add(new DialogueChoice
                                {
                                    Text = sourceChoice != null ? sourceChoice.Text : string.Empty
                                });
                            }
                        }

                        return copy;
                    }

                case DialogueEventNodeData eventSource:
                    {
                        DialogueEventNodeData copy = ScriptableObject.CreateInstance<DialogueEventNodeData>();
                        copy.name = eventSource.name;
                        copy.Initialize(position);
                        copy.NodeColor = eventSource.NodeColor;
                        copy.EventId = eventSource.EventId;
                        return copy;
                    }

                case EndNodeData endSource:
                    {
                        EndNodeData copy = ScriptableObject.CreateInstance<EndNodeData>();
                        copy.name = endSource.name;
                        copy.Initialize(position);
                        copy.NodeColor = endSource.NodeColor;
                        return copy;
                    }

                case StartNodeData:
                    Debug.LogWarning("Start node cannot be copied.");
                    return null;

                default:
                    Debug.LogWarning($"Copy/paste not implemented for node type: {source.GetType().Name}");
                    return null;
            }
        }

        private Port GetOutputPortByName(DialogueNodeView nodeView, string portName)
        {
            return nodeView.outputContainer.Children()
                .OfType<Port>()
                .FirstOrDefault(port => port.portName == portName);
        }

        private Port GetFirstInputPort(DialogueNodeView nodeView)
        {
            return nodeView.inputContainer.Children()
                .OfType<Port>()
                .FirstOrDefault();
        }

        private void OnUndoRedoPerformed()
        {
            _isUndoRedoRefresh = true;

            try
            {
                OnUndoRedoRequested?.Invoke();
                OnGraphModified?.Invoke();
            }
            finally
            {
                _isUndoRedoRefresh = false;
            }
        }

        private void OnAttachToPanel(AttachToPanelEvent evt)
        {
            EditorApplication.update -= OnEditorUpdate;
            EditorApplication.update += OnEditorUpdate;
            Focus();
        }

        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            EditorApplication.update -= OnEditorUpdate;
            Undo.undoRedoPerformed -= OnUndoRedoPerformed;
        }
    }
}