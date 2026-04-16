using System;
using System.Collections;
using System.Collections.Generic;
using DialogueSystem.Data.Nodes;
using DialogueSystem.Runtime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem.Runtime.Core
{
    public class DialogueUIController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _dialogueText;
        [SerializeField] private GameObject _continuePrompt;
        [SerializeField] private TextRevealController _textRevealController;

        [Header("Choices")]
        [SerializeField] private GameObject _choicesRoot;
        [SerializeField] private Button _choiceButtonPrefab;

        private readonly List<Button> _spawnedChoiceButtons = new();

        public bool IsRevealing => _textRevealController != null && _textRevealController.IsRevealing;

        private void Reset()
        {
            if (_root == null)
                _root = gameObject;
        }

        public void Show()
        {
            if (_root != null)
                _root.SetActive(true);
        }

        public void Hide()
        {
            if (_root != null)
                _root.SetActive(false);
        }

        public void ClearText()
        {
            if (_dialogueText != null)
                _dialogueText.text = string.Empty;
        }

        public void SetContinuePromptVisible(bool visible)
        {
            if (_continuePrompt != null)
                _continuePrompt.SetActive(visible);
        }

        public IEnumerator ShowDialogue(string text, TextRevealMode revealMode, float revealSpeed)
        {
            if (_dialogueText == null)
                yield break;

            if (_textRevealController == null)
            {
                _dialogueText.text = text ?? string.Empty;
                yield break;
            }

            yield return _textRevealController.Reveal(_dialogueText, text ?? string.Empty, revealMode, revealSpeed);
        }

        public void SkipReveal()
        {
            _textRevealController?.Skip();
        }

        public void ShowChoices(List<DialogueChoice> choices, Action<int> onSelected)
        {
            HideChoices();

            if (_choicesRoot == null || _choiceButtonPrefab == null)
                return;

            _choicesRoot.SetActive(true);

            if (choices == null)
                return;

            for (int i = 0; i < choices.Count; i++)
            {
                int capturedIndex = i;

                Button buttonInstance = Instantiate(_choiceButtonPrefab, _choicesRoot.transform);
                _spawnedChoiceButtons.Add(buttonInstance);

                TMP_Text buttonText = buttonInstance.GetComponentInChildren<TMP_Text>();
                if (buttonText != null)
                {
                    string choiceText = choices[i] != null && !string.IsNullOrWhiteSpace(choices[i].Text)
                        ? choices[i].Text
                        : $"Choice {i + 1}";

                    buttonText.text = choiceText;
                }

                buttonInstance.onClick.AddListener(() =>
                {
                    onSelected?.Invoke(capturedIndex);
                });
            }
        }

        public void HideChoices()
        {
            foreach (Button button in _spawnedChoiceButtons)
            {
                if (button != null)
                    Destroy(button.gameObject);
            }

            _spawnedChoiceButtons.Clear();

            if (_choicesRoot != null)
                _choicesRoot.SetActive(false);
        }
    }
}