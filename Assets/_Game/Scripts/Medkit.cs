using UnityEngine;

public class Medkit : MonoBehaviour
{
    [SerializeField] int healing = 30;

    void OnTriggerEnter(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();
        if (health != null && other.CompareTag("Player") && !health.IsDead)
        {
            health.Heal(healing);
            Destroy(gameObject);
        }
    }
}