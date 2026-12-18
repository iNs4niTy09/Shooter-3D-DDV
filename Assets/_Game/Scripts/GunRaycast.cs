using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GunRaycast : MonoBehaviour
{
    [SerializeField] Camera fpsCamera;
    [SerializeField] int damage = 25;
    [SerializeField] float maxDistance = 100f;
    [SerializeField] float shotsPerSecond = 5f;
    [SerializeField] int magazineSize = 12;
    [SerializeField] int reserveAmmo = 48;
    [SerializeField] float reloadSeconds = 1.8f;
    [SerializeField] LayerMask hitMask = ~0;

    float nextShot;
    bool reloading;
    int currentAmmo;

    public int CurrentAmmo => currentAmmo;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => reloading;

    void Awake()
    {
        currentAmmo = magazineSize;
        if (fpsCamera == null) Debug.LogError("GunRaycast: asigne FPS Camera.", this);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.Finished) return;
        if (Mouse.current == null || Keyboard.current == null || fpsCamera == null) return;
        if (Keyboard.current.rKey.wasPressedThisFrame && !reloading) StartCoroutine(Reload());
        if (Mouse.current.leftButton.isPressed && !reloading && Time.time >= nextShot) Shoot();
    }

    void Shoot()
    {
        if (currentAmmo <= 0) return;
        currentAmmo--;
        nextShot = Time.time + 1f / Mathf.Max(.1f, shotsPerSecond);
        Ray ray = fpsCamera.ViewportPointToRay(new Vector3(.5f, .5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, hitMask, QueryTriggerInteraction.Ignore))
        {
            Health target = hit.collider.GetComponentInParent<Health>();
            if (target != null && !hit.collider.transform.IsChildOf(fpsCamera.transform.root))
                target.TakeDamage(damage);
            Debug.DrawLine(ray.origin, hit.point, Color.yellow, 0.4f);
        }
    }

    IEnumerator Reload()
    {
        if (currentAmmo >= magazineSize || reserveAmmo <= 0) yield break;
        reloading = true;
        yield return new WaitForSeconds(reloadSeconds);
        int count = Mathf.Min(magazineSize - currentAmmo, reserveAmmo);
        currentAmmo += count;
        reserveAmmo -= count;
        reloading = false;
    }
}