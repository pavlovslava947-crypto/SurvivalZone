using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    [SerializeField] private ItemCollector _itemCollector;
    [SerializeField] private ItemData _keyData;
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
            bool hasKey = _itemCollector._itemsNames.Contains(_keyData.ItemName);

            if (hasKey)
            {
                if (_animator != null) _animator.SetBool("isOpen", true);
                if (_imageFader != null) StartCoroutine(_imageFader.FadeToBlack());
                SceneLoader.Instance.SceneLoad("MainMenu", 2f);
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
