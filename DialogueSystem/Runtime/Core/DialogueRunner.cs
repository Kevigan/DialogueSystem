using System;
using System.Collections;
using DialogueSystem.Data.Graphs;
using DialogueSystem.Data.Nodes;
using UnityEngine;

namespace DialogueSystem.Runtime.Core
{
    public class DialogueRunner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DialogueUIController _uiController;

        public event Action<DialogueGraph> DialogueStarted;
        public event Action<DialogueGraph> DialogueFinished;
        public event Action<string> DialogueEventRaised;

        private DialogueSession _session;
        private Coroutine _runRoutine;
        private bool _continueRequested;
        private DialogueGraph _activeGraph;
        private bool _finishEventRaised;

        public bool IsRunning => _session != null && _session.IsRunning;

        public void StartDialogue(DialogueGraph graph)
        {
            if (graph == null)
            {
                Debug.LogWarning("DialogueRunner: No graph provided.");
                return;
            }

            StopDialogue();

            _session = new DialogueSession(graph);
            _activeGraph = graph;
            _finishEventRaised = false;

            if (!_session.Start())
            {
                Debug.LogWarning("DialogueRunner: Could not start dialogue. Graph may be missing a Start node.");
                _activeGraph = null;
                return;
            }

            _continueRequested = false;

            if (_uiController != null)
            {
                _uiController.Show();
                _uiController.ClearText();
                _uiController.SetContinuePromptVisible(false);
                _uiController.HideChoices();
            }

            DialogueStarted?.Invoke(graph);

            _runRoutine = StartCoroutine(RunDialogue());
        }

        public void StopDialogue()
        {
            if (_runRoutine != null)
            {
                StopCoroutine(_runRoutine);
                _runRoutine = null;
            }

            if (_uiController != null)
            {
                _uiController.HideChoices();
                _uiController.Hide();
                _uiController.ClearText();
                _uiController.SetContinuePromptVisible(false);
            }

            bool wasRunning = _session != null && _session.IsRunning;
            DialogueGraph finishedGraph = _activeGraph;

            _session?.Stop();
            _session = null;
            _continueRequested = false;
            _activeGraph = null;

            if (wasRunning && finishedGraph != null && !_finishEventRaised)
            {
                _finishEventRaised = true;
                DialogueFinished?.Invoke(finishedGraph);
            }
        }

        public void RequestContinue()
        {
            if (_uiController != null && _uiController.IsRevealing)
            {
                _uiController.SkipReveal();
                return;
            }

            _continueRequested = true;
        }

        private IEnumerator RunDialogue()
        {
            while (_session != null && _session.IsRunning && _session.CurrentNode != null)
            {
                DialogueNodeData current = _session.CurrentNode;

                switch (current)
                {
                    case StartNodeData:
                        if (!_session.MoveNext("Next"))
                        {
                            EndDialogueWithWarning("Start node has no Next connection.");
                            yield break;
                        }
                        break;

                    case InputNodeData inputNode:
                        yield return HandleInputNode(inputNode);
                        break;

                    case DelayNodeData delayNode:
                        yield return HandleDelayNode(delayNode);
                        break;

                    case ChoiceNodeData choiceNode:
                        yield return HandleChoiceNode(choiceNode);
                        break;

                    case DialogueEventNodeData eventNode:
                        yield return HandleEventNode(eventNode);
                        break;

                    case EndNodeData:
                        StopDialogue();
                        yield break;

                    default:
                        EndDialogueWithWarning($"Unsupported node type: {current.GetType().Name}");
                        yield break;
                }
            }

            StopDialogue();
        }

        private IEnumerator HandleInputNode(InputNodeData node)
        {
            _continueRequested = false;

            if (_uiController != null)
            {
                _uiController.HideChoices();
                _uiController.SetContinuePromptVisible(false);
                yield return _uiController.ShowDialogue(node.DialogueText, node.RevealMode, node.RevealSpeed);
            }

            if (node.WaitForInput)
            {
                if (_uiController != null)
                    _uiController.SetContinuePromptVisible(true);

                yield return new WaitUntil(() => _continueRequested);

                if (_uiController != null)
                    _uiController.SetContinuePromptVisible(false);

                _continueRequested = false;
            }

            if (!_session.MoveNext("Next"))
            {
                EndDialogueWithWarning($"Dialogue node '{node.name}' has no Next connection.");
            }
        }

        private IEnumerator HandleDelayNode(DelayNodeData node)
        {
            float delay = Mathf.Max(0f, node.DelaySeconds);

            if (delay > 0f)
                yield return new WaitForSeconds(delay);

            if (!_session.MoveNext("Next"))
            {
                EndDialogueWithWarning($"Delay node '{node.name}' has no Next connection.");
            }
        }

        private IEnumerator HandleChoiceNode(ChoiceNodeData node)
        {
            int selectedChoiceIndex = -1;

            if (_uiController != null)
            {
                _uiController.SetContinuePromptVisible(false);
                _uiController.ShowChoices(node.Choices, index =>
                {
                    selectedChoiceIndex = index;
                });
            }

            yield return new WaitUntil(() => selectedChoiceIndex >= 0);

            if (_uiController != null)
            {
                _uiController.HideChoices();
            }

            string portName = $"Choice {selectedChoiceIndex}";

            if (!_session.MoveNext(portName))
            {
                EndDialogueWithWarning($"Choice node '{node.name}' has no connection on port '{portName}'.");
            }
        }

        private IEnumerator HandleEventNode(DialogueEventNodeData node)
        {
            DialogueEventRaised?.Invoke(node.EventId);

            if (!_session.MoveNext("Next"))
            {
                EndDialogueWithWarning($"Event node '{node.name}' has no Next connection.");
            }

            yield break;
        }

        private void EndDialogueWithWarning(string message)
        {
            Debug.LogWarning($"DialogueRunner: {message}");
            StopDialogue();
        }
    }
}