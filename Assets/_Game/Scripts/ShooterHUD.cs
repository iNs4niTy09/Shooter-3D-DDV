using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShooterHUD : MonoBehaviour
{
    [SerializeField] Health playerHealth;
    [SerializeField] GunRaycast gun;
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text ammoText;
    [SerializeField] TMP_Text objectiveText;
    [SerializeField] TMP_Text endText;
    [SerializeField] GameObject endPanel;

    void Update()
    {
        if (playerHealth != null && healthText != null)
            healthText.text = $"VIDA: {playerHealth.Current}/{playerHealth.Maximum}";

        if (gun != null && ammoText != null)
            ammoText.text = gun.IsReloading ? "RECARGANDO..." : $"MUNICIÓN: {gun.CurrentAmmo}/{gun.ReserveAmmo}";

        if (GameManager.Instance == null) return;

        if (objectiveText != null)
            objectiveText.text = $"OBJETIVO: {GameManager.Instance.Defeated}/{GameManager.Instance.RequiredEnemies}";

        if (endPanel != null) endPanel.SetActive(GameManager.Instance.Finished);
        if (endText != null) endText.text = GameManager.Instance.EndMessage;

        if (GameManager.Instance.Finished && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            GameManager.Instance.Restart();
    }
}