using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace GameTemplate
{
    /// <summary>
    /// GameManager는 게임의 전체 흐름을 제어하는 중앙 관리 클래스입니다.
    /// 싱글톤으로 구현되며 씬이 바뀌어도 파괴되지 않습니다. 게임 상태를 enum으로 정의하고
    /// 상태 전환에 따라 로직을 실행합니다. 상태 전환 시 이벤트를 발생시켜
    /// 다른 시스템(UI, 사운드 등)이 구독하도록 할 수 있습니다.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // 싱글톤 인스턴스
        public static GameManager Instance { get; private set; }

        // 게임 상태 열거형【439114607077929†L106-L120】
        public enum GameState
        {
            MainMenu,
            Gameplay,
            Paused,
            GameOver
        }

        // 현재 상태 프로퍼티
        public GameState CurrentState { get; private set; } = GameState.MainMenu;

        // 상태 변경 시 발생하는 이벤트 (옵션)
        public static event Action<GameState> OnGameStateChanged;

        private void Awake()
        {
            // 싱글톤 패턴 구현【439114607077929†L132-L151】
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject); // 씬 로드시 파괴되지 않도록 설정【333034375230076†L115-L123】
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // 초기 상태에 따라 필요한 초기화 수행
            ChangeState(GameState.MainMenu);
        }

        /// <summary>
        /// 새로운 게임 상태로 변경합니다. 동일한 상태로의 전환은 무시됩니다.
        /// 상태 전환 시 이벤트를 발행합니다.
        /// </summary>
        /// <param name="newState">새로운 게임 상태</param>
        public void ChangeState(GameState newState)
        {
            if (CurrentState == newState)
                return;

            CurrentState = newState;

            switch (newState)
            {
                case GameState.MainMenu:
                    // 메인 메뉴로 전환할 때 필요한 로직
                    LoadScene("MainMenu");
                    Time.timeScale = 1f; // 일시정지 해제
                    break;
                case GameState.Gameplay:
                    // 게임플레이 시작 로직
                    LoadScene("GameLevel");
                    Time.timeScale = 1f;
                    break;
                case GameState.Paused:
                    // 게임 일시정지: Time.timeScale을 0으로 설정하여 모든 물리 연산과 Update를 정지합니다【439114607077929†L296-L299】
                    Time.timeScale = 0f;
                    break;
                case GameState.GameOver:
                    // 게임 오버 화면 로딩 또는 처리를 여기서 수행
                    Time.timeScale = 0f;
                    break;
            }

            // 이벤트 발행 (구독자가 있는 경우 호출)
            OnGameStateChanged?.Invoke(newState);
        }

        /// <summary>
        /// 특정 이름의 씬을 로드합니다. Unity의 SceneManager.LoadScene은 Build Settings에 등록된 씬을 이름이나 인덱스로 로드합니다【79130756193861†L114-L141】.
        /// 이 메서드는 동기 로딩을 사용하므로, 큰 씬의 경우 LoadSceneAsync 사용을 고려하세요.
        /// </summary>
        /// <param name="sceneName">로드할 씬 이름</param>
        private void LoadScene(string sceneName)
        {
            // 비어 있으면 로드하지 않음
            if (string.IsNullOrEmpty(sceneName)) return;
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>
        /// 게임 플레이를 시작합니다. UI 버튼 등에 연결할 수 있습니다.
        /// </summary>
        public void StartGame()
        {
            ChangeState(GameState.Gameplay);
        }

        /// <summary>
        /// 게임을 일시정지합니다.
        /// </summary>
        public void PauseGame()
        {
            ChangeState(GameState.Paused);
        }

        /// <summary>
        /// 일시정지를 해제하고 게임 플레이로 돌아갑니다.
        /// </summary>
        public void ResumeGame()
        {
            ChangeState(GameState.Gameplay);
        }

        /// <summary>
        /// 게임을 종료하고 메인 메뉴로 돌아갑니다.
        /// </summary>
        public void ReturnToMenu()
        {
            ChangeState(GameState.MainMenu);
        }
    }
}