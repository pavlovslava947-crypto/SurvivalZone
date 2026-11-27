using System.Collections.Generic;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    [SerializeField] private ItemCollector _itemCollector;
    private ImageFader _imageFader;
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _imageFader = GetComponent<ImageFader>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            bool hasKey = _itemCollector._itemsNames.Contains("Ключ");

            if (hasKey)
            {
                _animator.SetBool("isOpen", true);
                StartCoroutine(_imageFader.FadeToBlack());
                SceneLoader.Instance.SceneLoad("Level2", 2f);
                // _audioSource.clip = _doorClip;
                // _audioSource.Play();
            }

            else
            {
                // _audioSource.clip = _dooraLockClip;
                // _audioSource.Play();
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _animator.SetBool("isOpen", false);
    }
}
