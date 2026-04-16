using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public class DelayNodeView : DialogueNodeView
    {
        private readonly DelayNodeData _delayNodeData;
        private Label _delayLabel;

        public DelayNodeView(DelayNodeData nodeData) : base(nodeData, "Delay")
        {
            _delayNodeData = nodeData;

            Port inputPort = CreateInputPort("In", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            Port outputPort = CreateOutputPort("Next", Port.Capacity.Single);
            outputContainer.Add(outputPort);

            _delayLabel = new Label();
            extensionContainer.Add(_delayLabel);

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
            if (_delayNodeData == null)
                return;

            _delayLabel.text = $"Seconds: {_delayNodeData.DelaySeconds:0.##}";
        }

        protected override Vector2 GetDefaultSize()
        {
            return new Vector2(220f, 120f);
        }
    }
}