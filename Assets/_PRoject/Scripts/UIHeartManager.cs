using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class UIHeartManager : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private GameObject _heartPrefab;
    private List<Image> _hearts = new List<Image>();

    // No sistema de corações, assumimos que 1 coração = 10 de vida (exemplo)
    [SerializeField] private float _healthPerHeart = 10f; 

    void Start()
    {
        _playerHealth.OnHealthChanged.AddListener(UpdateHearts);
        // Criar corações iniciais baseado na vida máxima
        // (Lógica simplificada: instanciar corações no início)
    }

    private void UpdateHearts(float healthPercentage)
    {
        // Aqui você habilitaria ou desabilitaria os corações da lista
        // conforme a vida atual cai.
    }
}