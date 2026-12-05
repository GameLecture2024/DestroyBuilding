using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BombWorld
{
    public sealed class TitleScreen : MonoBehaviour
    {
        public TMP_Text titleText;
        public TMP_Text subtitleText;
        public TMP_Text promptText;
        public Button startButton;
        public Button resetButton;
        public Button quitButton;
        public string targetScene = "DemolitionYard";

        bool loading;

        void Start()
        {
            if (startButton) startButton.onClick.AddListener(StartGame);
            if (resetButton) resetButton.onClick.AddListener(ResetProgress);
            if (quitButton) quitButton.onClick.AddListener(QuitGame);
        }

        void Update()
        {
            if (loading) return;

            if (promptText)
            {
                float alpha = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(Time.time * 2.5f));
                promptText.alpha = alpha;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            {
                StartGame();
            }
        }

        public void StartGame()
        {
            if (loading) return;
            loading = true;
            string sceneToLoad = string.IsNullOrEmpty(targetScene) ? YardProgress.YardScene : targetScene;
            SceneManager.LoadScene(sceneToLoad);
        }

        public void ResetProgress()
        {
            YardProgress.ResetProgressButton();
            if (promptText) promptText.text = "세이브 데이터가 초기화되었습니다. 시작 버튼을 누르세요.";
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
