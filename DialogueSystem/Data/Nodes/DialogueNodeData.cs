using System;
using System.Collections.Generic;
using UnityEngine;

namespace DialogueSystem.Data.Nodes
{
    [Serializable]
    public class DialogueNodeLink
    {
        [SerializeField] private string _portName;
        [SerializeField] private string _targetNodeGuid;

        public string PortName => _portName;
        public string TargetNodeGuid => _targetNodeGuid;

        public DialogueNodeLink(string portName, string targetNodeGuid)
        {
            _portName = portName;
            _targetNodeGuid = targetNodeGuid;
        }
    }

    public abstract class DialogueNodeData : ScriptableObject
    {
        [SerializeField] private string _guid;
        [SerializeField] private Vector2 _position;
        [SerializeField] private Color _nodeColor = new Color(0.22f, 0.22f, 0.22f, 1f);

        [HideInInspector]
        [SerializeField] private List<DialogueNodeLink> _outputLinks = new();

        public string Guid
        {
            get => _guid;
            set => _guid = value;
        }

        public Vector2 Position
        {
            get => _position;
            set => _position = value;
        }

        public Color NodeColor
        {
            get => _nodeColor;
            set => _nodeColor = value;
        }

        public IReadOnlyList<DialogueNodeLink> OutputLinks => _outputLinks;

        public void ClearLinks()
        {
            _outputLinks.Clear();
        }

        public void AddLink(string portName, string targetNodeGuid)
        {
            if (string.IsNullOrWhiteSpace(portName))
                return;

            if (string.IsNullOrWhiteSpace(targetNodeGuid))
                return;

            bool alreadyExists = _outputLinks.Exists(link =>
                link != null &&
                link.PortName == portName &&
                link.TargetNodeGuid == targetNodeGuid);

            if (alreadyExists)
                return;

            _outputLinks.Add(new DialogueNodeLink(portName, targetNodeGuid));
        }

        public void RemoveLinksForPort(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName))
                return;

            _outputLinks.RemoveAll(link => link != null && link.PortName == portName);
        }

        public virtual string GetInspectorTitle()
        {
            return name;
        }

        public virtual void Initialize(Vector2 position)
        {
            _guid = System.Guid.NewGuid().ToString();
            _position = position;
        }
    }
}