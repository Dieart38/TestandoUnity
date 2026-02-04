using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float _maxHealth = 100f;
    private float _currentHealth;

    [Header("Events")]
    public UnityEvent<float> OnHealthChanged; // Útil para atualizar barras de vida (UI)
    public UnityEvent OnDamageTaken;          // Para tocar sons ou piscar o sprite
    public UnityEvent OnDeath;                // Para destruir o objeto ou trocar animação

    public bool IsDead => _currentHealth <= 0;

    void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        _currentHealth -= amount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);

        OnHealthChanged?.Invoke(_currentHealth / _maxHealth); // Envia a porcentagem (0 a 1)
        OnDamageTaken?.Invoke();

        if (_currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        _currentHealth += amount;
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);
        OnHealthChanged?.Invoke(_currentHealth / _maxHealth);
    }

    private void Die()
    {
        OnDeath?.Invoke();
        // Opcional: Desativar componentes ou destruir o objeto
        Debug.Log(gameObject.name + " morreu!");
    }
}