using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] Health playerHealth;
    [SerializeField] int requiredEnemies = 3;

    public int Defeated { get; private set; }
    public int RequiredEnemies => requiredEnemies;
    public bool Finished { get; private set; }
    public string EndMessage { get; private set; } = "";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (!Finished && playerHealth != null && playerHealth.IsDead) End("MISIÓN FALLIDA");
    }

    public void EnemyDefeated()
    {
        if (Finished) return;
        Defeated++;
        if (Defeated >= requiredEnemies) End("MISIÓN COMPLETADA");
    }

    void End(string message)
    {
        Finished = true; EndMessage = message;
        FPSPlayer fps = FindFirstObjectByType<FPSPlayer>();
        if (fps != null) { fps.InputEnabled = false; fps.ReleaseCursor(); }
    }

    public void Restart() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    public void Quit() { Application.Quit(); }
}