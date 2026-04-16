using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Data.Nodes;
using UnityEngine;

namespace DialogueSystem.Data.Graphs
{
    [CreateAssetMenu(fileName = "DialogueGraph", menuName = "Dialogue System/Dialogue Graph")]
    public class DialogueGraph : ScriptableObject
    {
        [SerializeField] private List<DialogueNodeData> _nodes = new();

        public IReadOnlyList<DialogueNodeData> Nodes => _nodes;

        private void OnEnable()
        {
            if (_nodes == null)
            {
                _nodes = new List<DialogueNodeData>();
            }

            if (_nodes.Count == 0)
            {
                CreateDefaultNodes();
            }
        }

        public void AddNode(DialogueNodeData nodeData)
        {
            if (nodeData == null || _nodes.Contains(nodeData))
                return;

            _nodes.Add(nodeData);
        }

        public void RemoveNode(DialogueNodeData nodeData)
        {
            if (nodeData == null)
                return;

            _nodes.Remove(nodeData);
        }

        public void Clear()
        {
            _nodes.Clear();
        }

        public bool ValidateGraph(out List<string> validationMessages)
        {
            validationMessages = new List<string>();

            if (_nodes == null || _nodes.Count == 0)
            {
                validationMessages.Add("Graph is empty.");
                return false;
            }

            List<StartNodeData> startNodes = _nodes.OfType<StartNodeData>().ToList();
            List<EndNodeData> endNodes = _nodes.OfType<EndNodeData>().ToList();

            if (startNodes.Count == 0)
            {
                validationMessages.Add("Graph has no Start node.");
            }
            else if (startNodes.Count > 1)
            {
                validationMessages.Add($"Graph has multiple Start nodes ({startNodes.Count}).");
            }

            if (endNodes.Count == 0)
            {
                validationMessages.Add("Graph has no End node.");
            }

            HashSet<string> allNodeGuids = _nodes
                .Where(node => node != null && !string.IsNullOrWhiteSpace(node.Guid))
                .Select(node => node.Guid)
                .ToHashSet();

            foreach (DialogueNodeData node in _nodes)
            {
                if (node == null)
                {
                    validationMessages.Add("Graph contains a null node reference.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(node.Guid))
                {
                    validationMessages.Add($"Node '{node.name}' has no GUID.");
                    continue;
                }

                foreach (DialogueNodeLink link in node.OutputLinks)
                {
                    if (link == null)
                    {
                        validationMessages.Add($"Node '{node.name}' contains a null output link.");
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(link.PortName))
                    {
                        validationMessages.Add($"Node '{node.name}' has an output link with no port name.");
                    }

                    if (string.IsNullOrWhiteSpace(link.TargetNodeGuid))
                    {
                        validationMessages.Add($"Node '{node.name}' has an output link with no target GUID.");
                        continue;
                    }

                    if (!allNodeGuids.Contains(link.TargetNodeGuid))
                    {
                        validationMessages.Add(
                            $"Node '{node.name}' points to missing node GUID '{link.TargetNodeGuid}'.");
                    }
                }

                bool isEndNode = node is EndNodeData;
                bool hasOutputs = node.OutputLinks != null && node.OutputLinks.Count > 0;

                if (!isEndNode && !hasOutputs)
                {
                    validationMessages.Add($"Node '{node.name}' has no outgoing connection.");
                }

                if (node is ChoiceNodeData choiceNode)
                {
                    if (choiceNode.Choices == null || choiceNode.Choices.Count == 0)
                    {
                        validationMessages.Add($"Choice node '{node.name}' has no choices configured.");
                        continue;
                    }

                    for (int i = 0; i < choiceNode.Choices.Count; i++)
                    {
                        string portName = $"Choice {i}";

                        bool hasConnection = choiceNode.OutputLinks.Any(link =>
                            link != null && link.PortName == portName);

                        if (!hasConnection)
                        {
                            validationMessages.Add(
                                $"Choice node '{node.name}' is missing connection for '{portName}'.");
                        }
                    }
                }

                if (node is DialogueEventNodeData eventNode)
                {
                    if (string.IsNullOrWhiteSpace(eventNode.EventId))
                    {
                        validationMessages.Add($"Event node '{node.name}' has no Event Id.");
                    }

                    bool hasNext = eventNode.OutputLinks.Any(link =>
                        link != null && link.PortName == "Next");

                    if (!hasNext)
                    {
                        validationMessages.Add($"Event node '{node.name}' is missing a Next connection.");
                    }
                }
            }

            if (startNodes.Count == 1)
            {
                HashSet<string> reachableNodeGuids = GetReachableNodeGuids(startNodes[0]);

                foreach (DialogueNodeData node in _nodes)
                {
                    if (node == null || string.IsNullOrWhiteSpace(node.Guid))
                        continue;

                    if (!reachableNodeGuids.Contains(node.Guid))
                    {
                        validationMessages.Add($"Node '{node.name}' is unreachable from Start.");
                    }
                }
            }

            return validationMessages.Count == 0;
        }

        private HashSet<string> GetReachableNodeGuids(StartNodeData startNode)
        {
            HashSet<string> visited = new();

            Dictionary<string, DialogueNodeData> nodeLookup = _nodes
                .Where(node => node != null && !string.IsNullOrWhiteSpace(node.Guid))
                .GroupBy(node => node.Guid)
                .ToDictionary(group => group.Key, group => group.First());

            if (startNode == null || string.IsNullOrWhiteSpace(startNode.Guid))
                return visited;

            Stack<string> stack = new();
            stack.Push(startNode.Guid);

            while (stack.Count > 0)
            {
                string currentGuid = stack.Pop();

                if (!visited.Add(currentGuid))
                    continue;

                if (!nodeLookup.TryGetValue(currentGuid, out DialogueNodeData node))
                    continue;

                foreach (DialogueNodeLink link in node.OutputLinks)
                {
                    if (link == null || string.IsNullOrWhiteSpace(link.TargetNodeGuid))
                        continue;

                    if (!visited.Contains(link.TargetNodeGuid))
                    {
                        stack.Push(link.TargetNodeGuid);
                    }
                }
            }

            return visited;
        }

        private void CreateDefaultNodes()
        {
            StartNodeData startNode = CreateInstance<StartNodeData>();
            startNode.name = "Start Node";
            startNode.Initialize(new Vector2(100f, 200f));

            EndNodeData endNode = CreateInstance<EndNodeData>();
            endNode.name = "End Node";
            endNode.Initialize(new Vector2(450f, 200f));

            startNode.AddLink("Next", endNode.Guid);

            _nodes.Add(startNode);
            _nodes.Add(endNode);
        }
    }
}