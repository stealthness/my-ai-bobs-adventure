using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace _Scripts.Managers
{
    /// <summary>
    /// Thsis class will manage the Game UI, it will display the score, number lives and the room name.
    /// </summary>
    public class GameUIManager : MonoBehaviour
    {

        public static GameUIManager Instance;
        
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private GameObject[] livesSprites;
        [SerializeField] private TextMeshProUGUI roomNameText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button respawnButton;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Updates the score text in the UI to reflect the current score. This method should be called whenever the
        /// player's score changes.
        /// </summary>
        /// <param name="score"></param>
        public void UpdateScoreText(int score)
        {
            scoreText.text = score.ToString();
        }

        public void UpdateRoomName(string roomName)
        {
            if (roomNameText == null)
            {
                Debug.LogError("Room name text is not assigned.", this);
                return;
            }

            roomNameText.text = roomName;
        }

        public void UpdateLives(int lives)
        {
            for (int i = 0; i < livesSprites.Length; i++)
            {
                if (livesSprites[i] == null)
                {
                    Debug.LogError($"Life sprite at index {i} is not assigned.", this);
                    continue;
                }

                livesSprites[i].SetActive(i < lives);
            }
        }

        public void ShowGameOver()
        {
            if (gameOverPanel == null || respawnButton == null)
            {
                Debug.LogError("Game-over panel or respawn button is not assigned.", this);
                return;
            }

            gameOverPanel.SetActive(true);
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(respawnButton.gameObject);
            }
        }

        public void HideGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(false);
            }
        }
    }
}