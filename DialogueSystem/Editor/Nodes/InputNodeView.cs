using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public class InputNodeView : DialogueNodeView
    {
        private readonly InputNodeData _inputNodeData;

        private Label _textPreviewLabel;
        private Label _revealModeLabel;
        private Label _speedLabel;
        private Label _waitForInputLabel;

        public InputNodeView(InputNodeData nodeData) : base(nodeData, "Dialogue")
        {
            _inputNodeData = nodeData;

            Port inputPort = CreateInputPort("In", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            Port outputPort = CreateOutputPort("Next", Port.Capacity.Single);
            outputContainer.Add(outputPort);

            _textPreviewLabel = new Label();
            _revealModeLabel = new Label();
            _speedLabel = new Label();
            _waitForInputLabel = new Label();

            _textPreviewLabel.style.whiteSpace = WhiteSpace.Normal;
            _textPreviewLabel.style.flexWrap = Wrap.Wrap;
            _textPreviewLabel.style.maxHeight = 36;

            extensionContainer.Add(_textPreviewLabel);
            extensionContainer.Add(_revealModeLabel);
            extensionContainer.Add(_speedLabel);
            extensionContainer.Add(_waitForInputLabel);

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
            if (_inputNodeData == null)
                return;

            _textPreviewLabel.text = $"Text: {GetPreviewText(_inputNodeData.DialogueText)}";
            _revealModeLabel.text = $"Mode: {_inputNodeData.RevealMode}";
            _speedLabel.text = $"Speed: {_inputNodeData.RevealSpeed:0.##}";
            _waitForInputLabel.text = $"Wait: {_inputNodeData.WaitForInput}";
        }

        private string GetPreviewText(string fullText)
        {
            if (string.IsNullOrWhiteSpace(fullText))
                return "(empty)";

            string[] words = fullText.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);

            if (words.Length <= 3)
                return fullText;

            return $"{words[0]} {words[1]} {words[2]}...";
        }

        protected override Vector2 GetDefaultSize()
        {
            return new Vector2(260f, 160f);
        }
    }
}