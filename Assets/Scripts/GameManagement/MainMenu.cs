using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button levelSelectButton;
    [SerializeField] private Button characterButton;
    [SerializeField] private Button exitButton;

    private void Start()
    {
        AudioManager.PlayMenuMusic();

        levelSelectButton.onClick.AddListener(() => SceneManager.LoadScene("LevelSelectScene"));
        characterButton.onClick.AddListener(() => SceneManager.LoadScene("CharacterMenuScene"));
        exitButton.onClick.AddListener(QuitGame);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}