using DialogueSystem.Runtime.Core;
using UnityEngine;

public class DialogueEventListenerExample : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;

    private void OnEnable()
    {
        if (_runner == null)
            return;

        _runner.DialogueStarted += HandleDialogueStarted;
        _runner.DialogueFinished += HandleDialogueFinished;
        _runner.DialogueEventRaised += HandleDialogueEventRaised;
    }

    private void OnDisable()
    {
        if (_runner == null)
            return;

        _runner.DialogueStarted -= HandleDialogueStarted;
        _runner.DialogueFinished -= HandleDialogueFinished;
        _runner.DialogueEventRaised -= HandleDialogueEventRaised;
    }

    private void HandleDialogueStarted(DialogueSystem.Data.Graphs.DialogueGraph graph)
    {
        Debug.Log($"Dialogue started: {graph.name}");
    }

    private void HandleDialogueFinished(DialogueSystem.Data.Graphs.DialogueGraph graph)
    {
        Debug.Log($"Dialogue finished: {graph.name}");
    }

    private void HandleDialogueEventRaised(string eventId)
    {
        Debug.Log($"Dialogue event raised: {eventId}");

        if (eventId == "AcceptQuest")
        {
            // Do quest logic here.
        }
    }
}