using System;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour, IDamageble
{
    [SerializeField] private TextMeshProUGUI _healthText;
    public event Action<float> OnHealthChanged;
    public float _health = 100f;
    
    void Start()
    {
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        _health -= amount;
        OnHealthChanged?.Invoke(_health);
        UpdateUI();

        if( _health <= 0)
        {
            Die();
        }
    }
    private void UpdateUI()
    {
        _healthText.text = _health.ToString();
    }
    private void Die()
    {

    }
}
