using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Movelife.Core
{
    public sealed class GameManager : MonoBehaviour
    {
        [SerializeField] private int startingLives = 3;
        [SerializeField] private int targetScore = 60;
        [SerializeField] private int passiveScorePerSecond = 0;
        [SerializeField] private int pointsPerCollectible = 10;

        private float scoreAccumulator;
        private int encouragementIndex;
        private readonly string[] encouragementMessages =
        {
            "Muito bem!",
            "Continue!",
            "Voc\u00ea conseguiu!",
            "Otimo movimento!",
            "Isso ai!"
        };

        public static GameManager Instance { get; private set; }
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public bool IsPlaying { get; private set; }
        public int TargetScore => targetScore;
        public int PointsPerCollectible => pointsPerCollectible;

        public event Action GameStarted;
        public event Action<int> ScoreChanged;
        public event Action<int> LivesChanged;
        public event Action<string> PositiveMessageShown;
        public event Action<bool> GameEnded;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            StartGame();
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }

            scoreAccumulator += Time.deltaTime * passiveScorePerSecond;
            if (scoreAccumulator >= 1f)
            {
                int amount = Mathf.FloorToInt(scoreAccumulator);
                scoreAccumulator -= amount;
                AddScore(amount);
            }
        }

        public void StartGame()
        {
            Score = 0;
            Lives = startingLives;
            scoreAccumulator = 0f;
            encouragementIndex = 0;
            IsPlaying = true;
            GameStarted?.Invoke();
            ScoreChanged?.Invoke(Score);
            LivesChanged?.Invoke(Lives);
            PositiveMessageShown?.Invoke("Vamos jogar!");
        }

        public void AddScore(int amount)
        {
            if (!IsPlaying)
            {
                return;
            }

            Score = Mathf.Max(0, Score + amount);
            ScoreChanged?.Invoke(Score);

            if (Score >= targetScore)
            {
                EndGame(true);
            }
        }

        public void CollectItem()
        {
            ShowNextPositiveMessage();
            AddScore(pointsPerCollectible);
        }

        public void LoseLife()
        {
            if (!IsPlaying)
            {
                return;
            }

            Lives = Mathf.Max(0, Lives - 1);
            LivesChanged?.Invoke(Lives);

            if (Lives <= 0)
            {
                EndGame(false);
            }
            else
            {
                PositiveMessageShown?.Invoke("Continue!");
            }
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void ShowNextPositiveMessage()
        {
            if (encouragementMessages.Length == 0)
            {
                return;
            }

            PositiveMessageShown?.Invoke(encouragementMessages[encouragementIndex]);
            encouragementIndex = (encouragementIndex + 1) % encouragementMessages.Length;
        }

        private void EndGame(bool victory)
        {
            IsPlaying = false;
            PositiveMessageShown?.Invoke(victory ? "Voc\u00ea conseguiu!" : "Tente de novo.");
            GameEnded?.Invoke(victory);
        }
    }
}
