using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Data.Graphs;
using DialogueSystem.Data.Nodes;
using DialogueSystem.Editor.Graph;
using DialogueSystem.Editor.Nodes;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace DialogueSystem.Editor.Saving
{
    public class DialogueGraphSaveUtility
    {
        private readonly DialogueGraphView _graphView;

        private DialogueGraphSaveUtility(DialogueGraphView graphView)
        {
            _graphView = graphView;
        }

        public static DialogueGraphSaveUtility GetInstance(DialogueGraphView graphView)
        {
            return new DialogueGraphSaveUtility(graphView);
        }

        public void SaveGraph(DialogueGraph graph)
        {
            SyncGraphToAsset(graph);
            WriteAssetChanges(graph);
        }

        public void SyncGraphToAsset(DialogueGraph graph)
        {
            if (graph == null)
            {
                Debug.LogError("DialogueGraphSaveUtility: Graph is null.");
                return;
            }

            List<DialogueNodeView> nodeViews = _graphView.nodes
                .ToList()
                .OfType<DialogueNodeView>()
                .ToList();

            List<DialogueNodeData> currentNodeData = nodeViews
                .Select(nodeView => nodeView.NodeData)
                .Where(nodeData => nodeData != null)
                .Distinct()
                .ToList();

            SaveConnections(nodeViews);
            SaveNodes(graph, currentNodeData);
            RemoveUnusedNodeSubAssets(graph, currentNodeData);

            EditorUtility.SetDirty(graph);

            foreach (DialogueNodeData nodeData in currentNodeData)
            {
                EditorUtility.SetDirty(nodeData);
            }
        }

        public void WriteAssetChanges(DialogueGraph graph)
        {
            if (graph == null)
            {
                Debug.LogError("DialogueGraphSaveUtility: Graph is null.");
                return;
            }

            EditorUtility.SetDirty(graph);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Saved dialogue graph: {graph.name}");
        }

        public void LoadGraph(DialogueGraph graph)
        {
            if (graph == null)
            {
                Debug.LogError("DialogueGraphSaveUtility: Graph is null.");
                return;
            }

            _graphView.ClearGraph();

            Dictionary<string, DialogueNodeView> createdNodeViews = new();

            foreach (DialogueNodeData nodeData in graph.Nodes)
            {
                if (nodeData == null)
                    continue;

                DialogueNodeView nodeView = _graphView.CreateNodeViewFromData(nodeData);

                if (nodeView == null)
                    continue;

                _graphView.AddElement(nodeView);
                createdNodeViews[nodeData.Guid] = nodeView;
            }

            foreach (DialogueNodeData nodeData in graph.Nodes)
            {
                if (nodeData == null)
                    continue;

                if (!createdNodeViews.TryGetValue(nodeData.Guid, out DialogueNodeView fromNode))
                    continue;

                foreach (DialogueNodeLink link in nodeData.OutputLinks)
                {
                    if (link == null || string.IsNullOrWhiteSpace(link.TargetNodeGuid))
                        continue;

                    if (!createdNodeViews.TryGetValue(link.TargetNodeGuid, out DialogueNodeView toNode))
                        continue;

                    Port outputPort = fromNode.outputContainer.Children()
                        .OfType<Port>()
                        .FirstOrDefault(port => port.portName == link.PortName);

                    if (outputPort == null)
                        continue;

                    Port inputPort = toNode.inputContainer.Children()
                        .OfType<Port>()
                        .FirstOrDefault();

                    if (inputPort == null)
                        continue;

                    Edge edge = outputPort.ConnectTo(inputPort);
                    _graphView.AddElement(edge);
                }
            }

            Debug.Log($"Loaded dialogue graph: {graph.name}");
        }

        private void SaveConnections(List<DialogueNodeView> nodeViews)
        {
            foreach (DialogueNodeView nodeView in nodeViews)
            {
                if (nodeView.NodeData == null)
                    continue;

                nodeView.NodeData.ClearLinks();
                EditorUtility.SetDirty(nodeView.NodeData);
            }

            foreach (Edge edge in _graphView.edges.ToList())
            {
                if (edge.output?.node is not DialogueNodeView outputNodeView)
                    continue;

                if (edge.input?.node is not DialogueNodeView inputNodeView)
                    continue;

                if (outputNodeView.NodeData == null || inputNodeView.NodeData == null)
                    continue;

                string portName = edge.output.portName;
                outputNodeView.NodeData.AddLink(portName, inputNodeView.Guid);

                EditorUtility.SetDirty(outputNodeView.NodeData);
            }
        }

        private void SaveNodes(DialogueGraph graph, List<DialogueNodeData> currentNodeData)
        {
            graph.Clear();

            string graphPath = AssetDatabase.GetAssetPath(graph);

            foreach (DialogueNodeData nodeData in currentNodeData)
            {
                if (nodeData == null)
                    continue;

                graph.AddNode(nodeData);

                string nodePath = AssetDatabase.GetAssetPath(nodeData);

                if (string.IsNullOrEmpty(nodePath))
                {
                    AssetDatabase.AddObjectToAsset(nodeData, graph);
                }
                else if (nodePath != graphPath)
                {
                    Debug.LogWarning(
                        $"Node '{nodeData.name}' belongs to a different asset at '{nodePath}' and was not moved.");
                }

                EditorUtility.SetDirty(nodeData);
            }
        }

        private void RemoveUnusedNodeSubAssets(DialogueGraph graph, List<DialogueNodeData> currentNodeData)
        {
            string graphPath = AssetDatabase.GetAssetPath(graph);
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(graphPath);

            HashSet<DialogueNodeData> activeNodes = new(currentNodeData);

            foreach (Object asset in assets)
            {
                if (asset == null || asset == graph)
                    continue;

                if (asset is DialogueNodeData nodeData && !activeNodes.Contains(nodeData))
                {
                    Object.DestroyImmediate(nodeData, true);
                }
            }
        }
    }
}