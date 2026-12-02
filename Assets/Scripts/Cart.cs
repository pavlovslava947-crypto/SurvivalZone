using System;
using UnityEngine;

public class Cart : MonoBehaviour
{
    [SerializeField] private GameObject _wall;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Cart"))
        {
            if (_wall != null) _wall.SetActive(false);

            if(_spriteRenderer != null) _spriteRenderer.enabled = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Cart"))
        {
           if(_wall != null) _wall.SetActive(true);

            if(_spriteRenderer != null) _spriteRenderer.enabled = true;
        }
    }
}
