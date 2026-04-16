using System.Collections;
using System.Text;
using DialogueSystem.Runtime.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystem.Runtime.Core
{
    public class TextRevealController : MonoBehaviour
    {
        public bool IsRevealing { get; private set; }

        private bool _skipRequested;

        public IEnumerator Reveal(TMP_Text targetText, string fullText, TextRevealMode mode, float speed)
        {
            if (targetText == null)
                yield break;

            fullText ??= string.Empty;
            speed = Mathf.Max(0f, speed);
            _skipRequested = false;
            IsRevealing = true;

            switch (mode)
            {
                case TextRevealMode.Instant:
                    targetText.text = fullText;
                    break;

                case TextRevealMode.LetterByLetter:
                    yield return RevealLetters(targetText, fullText, speed);
                    break;

                case TextRevealMode.WordByWord:
                    yield return RevealWords(targetText, fullText, speed);
                    break;

                default:
                    targetText.text = fullText;
                    break;
            }

            targetText.text = fullText;
            IsRevealing = false;
            _skipRequested = false;
        }

        public void Skip()
        {
            _skipRequested = true;
        }

        private IEnumerator RevealLetters(TMP_Text targetText, string fullText, float speed)
        {
            if (speed <= 0f)
            {
                targetText.text = fullText;
                yield break;
            }

            StringBuilder builder = new StringBuilder(fullText.Length);
            float delay = 1f / speed;

            targetText.text = string.Empty;

            for (int i = 0; i < fullText.Length; i++)
            {
                if (_skipRequested)
                    yield break;

                builder.Append(fullText[i]);
                targetText.text = builder.ToString();

                yield return new WaitForSeconds(delay);
            }
        }

        private IEnumerator RevealWords(TMP_Text targetText, string fullText, float speed)
        {
            if (speed <= 0f)
            {
                targetText.text = fullText;
                yield break;
            }

            string[] words = fullText.Split(' ');
            float delay = 1f / speed;

            targetText.text = string.Empty;

            for (int i = 0; i < words.Length; i++)
            {
                if (_skipRequested)
                    yield break;

                targetText.text = string.Join(" ", words, 0, i + 1);

                yield return new WaitForSeconds(delay);
            }
        }
    }
}