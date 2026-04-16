using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public class DialogueEventNodeView : DialogueNodeView
    {
        private readonly DialogueEventNodeData _eventNodeData;
        private Label _eventIdLabel;

        public DialogueEventNodeView(DialogueEventNodeData nodeData) : base(nodeData, "Event")
        {
            _eventNodeData = nodeData;

            Port inputPort = CreateInputPort("In", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            Port outputPort = CreateOutputPort("Next", Port.Capacity.Single);
            outputContainer.Add(outputPort);

            _eventIdLabel = new Label();
            _eventIdLabel.style.whiteSpace = WhiteSpace.Normal;
            _eventIdLabel.style.flexWrap = Wrap.Wrap;
            extensionContainer.Add(_eventIdLabel);

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
            if (_eventNodeData == null)
                return;

            _eventIdLabel.text = $"Event Id: {GetDisplayText(_eventNodeData.EventId)}";
        }

        private string GetDisplayText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "(empty)" : value;
        }

        protected override Vector2 GetDefaultSize()
        {
            return new Vector2(250f, 130f);
        }
    }
}