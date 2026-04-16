using DialogueSystem.Data.Nodes;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Nodes
{
    public abstract class DialogueNodeView : Node
    {
        public string Guid => NodeData != null ? NodeData.Guid : string.Empty;
        public DialogueNodeData NodeData { get; private set; }

        protected DialogueNodeView(DialogueNodeData nodeData, string nodeTitle)
        {
            NodeData = nodeData;
            title = nodeTitle;

            if (NodeData != null)
            {
                SetPosition(new Rect(NodeData.Position, GetDefaultSize()));
            }

            ApplyNodeStyling();
        }

        protected virtual Vector2 GetDefaultSize()
        {
            return new Vector2(200f, 150f);
        }

        protected Port CreateInputPort(string portName = "", Port.Capacity capacity = Port.Capacity.Multi)
        {
            Port port = InstantiatePort(
                Orientation.Horizontal,
                Direction.Input,
                capacity,
                typeof(bool));

            port.portName = portName;
            return port;
        }

        protected Port CreateOutputPort(string portName = "", Port.Capacity capacity = Port.Capacity.Single)
        {
            Port port = InstantiatePort(
                Orientation.Horizontal,
                Direction.Output,
                capacity,
                typeof(bool));

            port.portName = portName;
            return port;
        }

        public override void SetPosition(Rect newPos)
        {
            base.SetPosition(newPos);

            if (NodeData != null && NodeData.Position != newPos.position)
            {
                Undo.RecordObject(NodeData, "Move Dialogue Node");
                NodeData.Position = newPos.position;
                EditorUtility.SetDirty(NodeData);
            }
        }

        public override void OnSelected()
        {
            base.OnSelected();

            if (NodeData != null)
            {
                Selection.activeObject = NodeData;
            }
        }

        public void ApplyNodeStyling()
        {
            if (NodeData == null)
                return;

            titleContainer.style.backgroundColor = new StyleColor(NodeData.NodeColor);
        }

        public abstract void RefreshView();
    }
}