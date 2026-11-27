using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string _itemName;
    [SerializeField] private string _itemType;
    [SerializeField] private Sprite _itemImage;
    [SerializeField] private AudioClip _itemAudioClip;

    public string ItemName => _itemName;
    public string ItemType => _itemType;
    public Sprite ItemImage => _itemImage;
    public AudioClip ItemAudioClip => _itemAudioClip;
}
