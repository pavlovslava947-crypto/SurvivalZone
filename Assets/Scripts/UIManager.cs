using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Ссылки")]

    [SerializeField] private Health _health;
    [SerializeField] private DoorSystem _doorSystem;

    [Header("UI элементы")]

    [SerializeField] private Image _healthBar;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private GameObject _pausePanel;
    private float _maxHealth;
    private void Start()
    {
        _health.OnHealthChanged += UpdateUI;
        _health.OnPlayerDie += DefeatMenuEnable;
        _doorSystem.OnPlayerWin += WinPanelEnable;

        _maxHealth = _health._health;

        _defeatPanel.SetActive(false);
        _winPanel.SetActive(false);
        _pausePanel.SetActive(false);
    }

    private void UpdateUI(float currentHealth)
    {
      _healthBar.fillAmount = currentHealth / _maxHealth;
    }

    private void DefeatMenuEnable()
    {
        _defeatPanel.SetActive(true);

        _health.OnHealthChanged -= UpdateUI;
        _health.OnPlayerDie -= DefeatMenuEnable;
        _doorSystem.OnPlayerWin -= WinPanelEnable;
    }

    private void WinPanelEnable()
    {
        _winPanel.SetActive(true);

        _health.OnHealthChanged -= UpdateUI;
        _health.OnPlayerDie -= DefeatMenuEnable;
        _doorSystem.OnPlayerWin -= WinPanelEnable;
    }

    public void PausePanelEnable()
    {
        _pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void PausePanelDisable()
    {
        _pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }
}
