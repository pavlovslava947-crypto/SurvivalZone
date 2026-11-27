using System;
using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(collision.TryGetComponent<ITakeble>(out var takeble))
            {
                takeble.Collect(_itemData.ItemName, _itemData.ItemType, _itemData.ItemImage, _itemData.ItemAudioClip);
            }

            Destroy(gameObject);
        }
    }
}
