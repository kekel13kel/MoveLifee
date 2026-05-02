using Movelife.Core;
using Movelife.Motion;
using UnityEngine;
using UnityEngine.UI;

namespace Movelife.UI
{
    public sealed class GameUIController : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Text livesText;
        [SerializeField] private Text statusText;
        [SerializeField] private Text instructionText;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private Text resultTitleText;
        [SerializeField] private Text resultMessageText;
        [SerializeField] private Button restartButton;
        [SerializeField] private WebcamMotionDetector motionDetector;

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameStarted += HandleGameStarted;
                GameManager.Instance.ScoreChanged += HandleScoreChanged;
                GameManager.Instance.LivesChanged += HandleLivesChanged;
                GameManager.Instance.PositiveMessageShown += HandlePositiveMessage;
                GameManager.Instance.GameEnded += HandleGameEnded;
            }

            if (motionDetector != null)
            {
                motionDetector.MotionDetected += HandleMotionDetected;
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(Restart);
                restartButton.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameStarted -= HandleGameStarted;
                GameManager.Instance.ScoreChanged -= HandleScoreChanged;
                GameManager.Instance.LivesChanged -= HandleLivesChanged;
                GameManager.Instance.PositiveMessageShown -= HandlePositiveMessage;
                GameManager.Instance.GameEnded -= HandleGameEnded;
            }

            if (motionDetector != null)
            {
                motionDetector.MotionDetected -= HandleMotionDetected;
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(Restart);
            }
        }

        private void HandleGameStarted()
        {
            SetStatus("Vamos jogar!");
            SetInstructions("Bracos para cima: pular.");
            if (restartButton != null)
            {
                restartButton.gameObject.SetActive(false);
            }

            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }
        }

        private void HandleScoreChanged(int score)
        {
            if (scoreText != null)
            {
                int target = GameManager.Instance != null ? GameManager.Instance.TargetScore : 0;
                scoreText.text = $"Pontos: {score}/{target}";
            }
        }

        private void HandleLivesChanged(int lives)
        {
            if (livesText != null)
            {
                livesText.text = $"Vidas: {lives}";
            }
        }

        private void HandleGameEnded(bool victory)
        {
            string title = victory ? "Vitoria!" : "Tente de novo";
            string message = victory ? "Voc\u00ea conseguiu! Muito bem!" : "Continue! Sem pressa.";
            SetStatus(title);
            SetInstructions(message);

            if (resultPanel != null)
            {
                resultPanel.SetActive(true);
            }

            if (resultTitleText != null)
            {
                resultTitleText.text = title;
            }

            if (resultMessageText != null)
            {
                resultMessageText.text = message;
            }

            if (restartButton != null)
            {
                restartButton.gameObject.SetActive(true);
            }
        }

        private void HandlePositiveMessage(string message)
        {
            SetStatus(message);
        }

        private void HandleMotionDetected(PlayerMotion motion)
        {
            string message = motion.Gesture switch
            {
                PlayerGesture.Still => "Devagar",
                PlayerGesture.ArmsRaised => "Muito bem!",
                PlayerGesture.LeftArmRaised => "Braco esquerdo detectado",
                PlayerGesture.RightArmRaised => "Braco direito detectado",
                PlayerGesture.Jump => "Muito bem!",
                PlayerGesture.RunInPlace => "Continue!",
                _ => "Muito bem!"
            };

            SetStatus(message);
        }

        private void Restart()
        {
            GameManager.Instance?.Restart();
        }

        private void SetStatus(string value)
        {
            if (statusText != null)
            {
                statusText.text = value;
            }
        }

        private void SetInstructions(string value)
        {
            if (instructionText != null)
            {
                instructionText.text = value;
            }
        }
    }
}
