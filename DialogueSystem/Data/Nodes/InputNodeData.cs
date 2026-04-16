using DialogueSystem.Runtime.UI;
using UnityEngine;

namespace DialogueSystem.Data.Nodes
{
    public class InputNodeData : DialogueNodeData
    {
        [TextArea(3, 8)]
        [SerializeField] private string _dialogueText = "New dialogue...";

        [SerializeField] private TextRevealMode _revealMode = TextRevealMode.LetterByLetter;
        [SerializeField] private float _revealSpeed = 30f;
        [SerializeField] private bool _waitForInput = true;

        public string DialogueText
        {
            get => _dialogueText;
            set => _dialogueText = value ?? string.Empty;
        }

        public TextRevealMode RevealMode
        {
            get => _revealMode;
            set => _revealMode = value;
        }

        public float RevealSpeed
        {
            get => _revealSpeed;
            set => _revealSpeed = Mathf.Max(0f, value);
        }

        public bool WaitForInput
        {
            get => _waitForInput;
            set => _waitForInput = value;
        }

        public override string GetInspectorTitle()
        {
            return "Dialogue Node";
        }
    }
}