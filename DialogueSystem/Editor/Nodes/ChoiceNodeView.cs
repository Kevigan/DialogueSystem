using System.Collections.Generic;
using System.Linq;
using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public class ChoiceNodeView : DialogueNodeView
    {
        private readonly ChoiceNodeData _choiceNodeData;
        private readonly List<Port> _choiceOutputPorts = new();

        private Label _choicesLabel;

        public ChoiceNodeView(ChoiceNodeData nodeData) : base(nodeData, "Choice")
        {
            _choiceNodeData = nodeData;

            Port inputPort = CreateInputPort("In", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            _choicesLabel = new Label();
            _choicesLabel.style.whiteSpace = WhiteSpace.Normal;
            _choicesLabel.style.flexWrap = Wrap.Wrap;
            extensionContainer.Add(_choicesLabel);

            RebuildChoicePorts(forceFullRebuild: true);
            RefreshChoicesLabel();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
            if (_choiceNodeData == null)
                return;

            RebuildChoicePorts(forceFullRebuild: false);
            RefreshChoicesLabel();
            RefreshExpandedState();
            RefreshPorts();
        }

        private void RebuildChoicePorts(bool forceFullRebuild)
        {
            int desiredCount = _choiceNodeData.Choices != null ? _choiceNodeData.Choices.Count : 0;

            if (forceFullRebuild)
            {
                RemoveAllChoicePorts();
            }

            while (_choiceOutputPorts.Count > desiredCount)
            {
                RemoveChoicePortAt(_choiceOutputPorts.Count - 1);
            }

            while (_choiceOutputPorts.Count < desiredCount)
            {
                int index = _choiceOutputPorts.Count;
                Port outputPort = CreateOutputPort($"Choice {index}", Port.Capacity.Single);
                _choiceOutputPorts.Add(outputPort);
                outputContainer.Add(outputPort);
            }

            for (int i = 0; i < _choiceOutputPorts.Count; i++)
            {
                _choiceOutputPorts[i].portName = $"Choice {i}";
            }
        }

        private void RemoveAllChoicePorts()
        {
            for (int i = _choiceOutputPorts.Count - 1; i >= 0; i--)
            {
                RemoveChoicePortAt(i);
            }
        }

        private void RemoveChoicePortAt(int index)
        {
            if (index < 0 || index >= _choiceOutputPorts.Count)
                return;

            Port port = _choiceOutputPorts[index];
            _choiceOutputPorts.RemoveAt(index);

            GraphView graphView = GetFirstAncestorOfType<GraphView>();

            if (port != null)
            {
                List<Edge> connectedEdges = port.connections != null
                    ? port.connections.ToList()
                    : new List<Edge>();

                foreach (Edge edge in connectedEdges)
                {
                    edge.input?.Disconnect(edge);
                    edge.output?.Disconnect(edge);

                    if (graphView != null)
                        graphView.RemoveElement(edge);
                }

                if (outputContainer.Contains(port))
                    outputContainer.Remove(port);
            }
        }

        private void RefreshChoicesLabel()
        {
            if (_choiceNodeData.Choices == null || _choiceNodeData.Choices.Count == 0)
            {
                _choicesLabel.text = "Choices:\n- (none)";
                return;
            }

            List<string> lines = new List<string>();

            for (int i = 0; i < _choiceNodeData.Choices.Count; i++)
            {
                string text = _choiceNodeData.Choices[i] != null &&
                              !string.IsNullOrWhiteSpace(_choiceNodeData.Choices[i].Text)
                    ? _choiceNodeData.Choices[i].Text
                    : "(empty)";

                lines.Add($"- {i}: {text}");
            }

            _choicesLabel.text = "Choices:\n" + string.Join("\n", lines);
        }

        protected override Vector2 GetDefaultSize()
        {
            return new Vector2(280f, 180f);
        }
    }
}