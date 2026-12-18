using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] string levelSceneName = "Level01";

    public void Play() { SceneManager.LoadScene(levelSceneName); }
    public void Exit() { Application.Quit(); }
}