using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollector : MonoBehaviour, ITakeble
{
    [Header("Настройки панели")]

    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private GameObject _itemPanel;
    [SerializeField] private float _interval = 3f;
    [SerializeField] private Image _panelImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _typeText;
    public List<string> _itemsNames = new List<string>();
    private int _itemsCount = 0;
    
    public void Collect(string name, string itemType, Sprite itemImage, AudioClip itemSound)
    {
        _itemsCount++;
        _itemsNames.Add(name);

        StartCoroutine(PanelLifeTime());

        if (_panelImage != null && _nameText != null && _typeText != null && _audioSource != null)
        {
            _panelImage.sprite = itemImage;

            _nameText.text = name;
            _typeText.text = itemType;

            _audioSource.clip = itemSound;
            _audioSource.Play();
        }
    }

    private IEnumerator PanelLifeTime()
    {
        _itemPanel.SetActive(true);

        yield return new WaitForSeconds(_interval);

        _itemPanel.SetActive(false);
    }

    
}
