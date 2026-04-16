using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public class KnotNodeView : DialogueNodeView
    {
        public KnotNodeView(KnotNodeData nodeData) : base(nodeData, string.Empty)
        {
            Port inputPort = CreateInputPort("", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            Port outputPort = CreateOutputPort("", Port.Capacity.Single);
            outputContainer.Add(outputPort);

            titleContainer.style.display = DisplayStyle.None;

            style.minWidth = 50f;
            style.width = 50f;
            style.minHeight = 50f;
            style.height = 50f;

            mainContainer.style.paddingLeft = 4f;
            mainContainer.style.paddingRight = 4f;
            mainContainer.style.paddingTop = 4f;
            mainContainer.style.paddingBottom = 4f;

            extensionContainer.style.display = DisplayStyle.None;
            topContainer.style.display = DisplayStyle.None;

            mainContainer.style.borderTopLeftRadius = 25f;
            mainContainer.style.borderTopRightRadius = 25f;
            mainContainer.style.borderBottomLeftRadius = 25f;
            mainContainer.style.borderBottomRightRadius = 25f;

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
        }

        protected override Vector2 GetDefaultSize()
        {
            return new Vector2(50f, 50f);
        }
    }
}