using UnityEngine;

namespace DialogueSystem.Data.Nodes
{
    public class DialogueEventNodeData : DialogueNodeData
    {
        [SerializeField] private string _eventId = "EventId";

        public string EventId
        {
            get => _eventId;
            set => _eventId = value ?? string.Empty;
        }

        public override string GetInspectorTitle()
        {
            return "Dialogue Event Node";
        }
    }
}