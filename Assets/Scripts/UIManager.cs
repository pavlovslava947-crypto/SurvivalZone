using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Image _healthBar;
    private float _maxHealth;
    private void Start()
    {
        _health.OnHealthChanged += UpdateUI;
        _maxHealth = _health._health;
    }

    private void OnDisable()
    {
        _health.OnHealthChanged -= UpdateUI;
    }

    private void UpdateUI(float currentHealth)
    {
      _healthBar.fillAmount = currentHealth / _maxHealth;
    }
}
