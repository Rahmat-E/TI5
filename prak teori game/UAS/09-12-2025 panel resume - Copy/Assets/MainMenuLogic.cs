using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLogic : MonoBehaviour
{
    public GameObject PanelMainMenu;
    public GameObject PanelOption;
    public AudioSource clickSound;      // SFX button
    public AudioSource bgm;             // Backsound Main Menu

    void Start()
    {
        // Pastikan backsound play
        if (bgm != null && !bgm.isPlaying)
            bgm.Play();
    }

    public void OpenOption()
    {
        clickSound?.Play();
        PanelMainMenu.SetActive(false);
        PanelOption.SetActive(true);
    }

    public void BackToMainMenu(){
        clickSound?.Play();
        PanelMainMenu.SetActive(true);
        PanelOption.SetActive(false);
    }

    public void OpenGamePlay()
    {
        clickSound?.Play();
        SceneManager.LoadScene("Maze");
    }

    public void QuitGame()
    {
        clickSound?.Play();
        Debug.Log("Quit Game Pressed");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
