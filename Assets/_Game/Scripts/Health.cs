using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 100;
    [SerializeField] UnityEvent onDeath;

    public int Current { get; private set; }
    public int Maximum => maxHealth;
    public bool IsDead => Current <= 0;

    void Awake() { Current = Mathf.Max(1, maxHealth); }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        Current = Mathf.Max(0, Current - amount);
        if (Current == 0) onDeath?.Invoke();
    }

    public void Heal(int amount)
    {
        if (!IsDead && amount > 0) Current = Mathf.Min(Maximum, Current + amount);
    }
}