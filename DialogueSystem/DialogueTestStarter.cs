using UnityEngine;
using DialogueSystem.Runtime.Core;
using DialogueSystem.Data.Graphs;

public class DialogueTestStarter : MonoBehaviour
{
    [SerializeField] private DialogueRunner _runner;
    [SerializeField] private DialogueGraph _graph;

    private void Start()
    {
        _runner.StartDialogue(_graph);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("SPACE pressed");
            _runner.RequestContinue();
        }
    }
}