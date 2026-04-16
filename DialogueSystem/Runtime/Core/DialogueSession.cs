using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Data.Graphs;
using DialogueSystem.Data.Nodes;

namespace DialogueSystem.Runtime.Core
{
    public class DialogueSession
    {
        private readonly DialogueGraph _graph;
        private readonly Dictionary<string, DialogueNodeData> _nodeLookup;

        public DialogueGraph Graph => _graph;
        public DialogueNodeData CurrentNode { get; private set; }
        public bool IsRunning { get; private set; }

        public DialogueSession(DialogueGraph graph)
        {
            _graph = graph;

            _nodeLookup = graph.Nodes
                .Where(node => node != null && !string.IsNullOrWhiteSpace(node.Guid))
                .GroupBy(node => node.Guid)
                .ToDictionary(group => group.Key, group => group.First());
        }

        public bool Start()
        {
            if (_graph == null)
                return false;

            StartNodeData startNode = _graph.Nodes.OfType<StartNodeData>().FirstOrDefault();
            if (startNode == null)
                return false;

            CurrentNode = startNode;
            IsRunning = true;
            return true;
        }

        public void Stop()
        {
            CurrentNode = null;
            IsRunning = false;
        }

        public bool MoveToNode(string nodeGuid)
        {
            if (string.IsNullOrWhiteSpace(nodeGuid))
                return false;

            if (!_nodeLookup.TryGetValue(nodeGuid, out DialogueNodeData nextNode))
                return false;

            CurrentNode = nextNode;
            return true;
        }

        public bool MoveNext(string portName = "Next")
        {
            if (CurrentNode == null)
                return false;

            DialogueNodeLink link = CurrentNode.OutputLinks
                .FirstOrDefault(l => l != null && l.PortName == portName);

            if (link == null)
                return false;

            return MoveToNode(link.TargetNodeGuid);
        }

        public bool HasConnection(string portName)
        {
            if (CurrentNode == null)
                return false;

            return CurrentNode.OutputLinks.Any(l => l != null && l.PortName == portName);
        }

        public string GetConnectedGuid(string portName)
        {
            if (CurrentNode == null)
                return null;

            return CurrentNode.OutputLinks
                .FirstOrDefault(l => l != null && l.PortName == portName)
                ?.TargetNodeGuid;
        }
    }
}