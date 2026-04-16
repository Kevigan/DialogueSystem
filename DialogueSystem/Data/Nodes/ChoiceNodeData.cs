using DialogueSystem.Data.Nodes;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueChoice
{
    public string Text;
}

public class ChoiceNodeData : DialogueNodeData
{
    [SerializeField] private List<DialogueChoice> _choices = new();

    public List<DialogueChoice> Choices => _choices;

    public override string GetInspectorTitle()
    {
        return "Choice Node";
    }
}