using System;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour, IDamageble
{
    [SerializeField] private TextMeshProUGUI _healthText;
    public event Action<float> OnHealthChanged;
    public event Action OnPlayerDie;
    public float _health = 100f;
    private Animator _animator;
    private PlayerMovement _playerMovement;

    void Awake()
    {
        _animator = GetComponent<Animator>();
        _playerMovement = GetComponent<PlayerMovement>();
    }
    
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
        OnPlayerDie?.Invoke();
        if(_animator != null) _animator.SetTrigger("Die");
        if(_playerMovement != null) _playerMovement.enabled = false;
        Destroy(gameObject, 2f);
    }
}
