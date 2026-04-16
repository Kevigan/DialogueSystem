using DialogueSystem.Data.Nodes;
using UnityEditor.Experimental.GraphView;

namespace DialogueSystem.Editor.Nodes
{
    public class StartNodeView : DialogueNodeView
    {
        public StartNodeView(StartNodeData nodeData) : base(nodeData, "Start")
        {
            Port outputPort = CreateOutputPort("Next", Port.Capacity.Single);
            outputContainer.Add(outputPort);

            RefreshView();
            RefreshExpandedState();
            RefreshPorts();
        }

        public override void RefreshView()
        {
        }
    }
}