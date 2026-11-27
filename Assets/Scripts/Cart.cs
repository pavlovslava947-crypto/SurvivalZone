using System;
using UnityEngine;

public class Cart : MonoBehaviour
{
    [SerializeField] private GameObject _wall;
    [SerializeField] private float _force = 2f;
    private Rigidbody2D _rb;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("InterectivePlane") || collision.CompareTag("Player"))
        {
            _wall.SetActive(false);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("InterectivePlane") || collision.CompareTag("Player"))
        {
            _wall.SetActive(true);
        }
    }
}
