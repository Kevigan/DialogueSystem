using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;

namespace DialogueSystem.Editor.Nodes
{
    public class EndNodeView : DialogueNodeView
    {
        public EndNodeView(EndNodeData nodeData) : base(nodeData, "End")
        {
            Port inputPort = CreateInputPort("In", Port.Capacity.Multi);
            inputContainer.Add(inputPort);

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
        }
    }
}