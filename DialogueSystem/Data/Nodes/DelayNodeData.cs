using UnityEngine;

namespace DialogueSystem.Data.Nodes
{
    public class DelayNodeData : DialogueNodeData
    {
        [SerializeField] private float _delaySeconds = 1f;

        public float DelaySeconds
        {
            get => _delaySeconds;
            set => _delaySeconds = Mathf.Max(0f, value);
        }

        public override string GetInspectorTitle()
        {
            return "Delay Node";
        }
    }
}