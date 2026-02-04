using UnityEngine;
using UnityEngine.UI;

public class UIHealthBar : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Health _playerHealth;

    void Start()
    {
        // Inscreve o slider no evento de mudança de vida
        _playerHealth.OnHealthChanged.AddListener(UpdateBar);
    }

    private void UpdateBar(float healthPercentage)
    {
        _slider.value = healthPercentage; // O Slider vai de 0 a 1 por padrão
    }
}