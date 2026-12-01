using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class StickSystem : MonoBehaviour
{
    private bool _canPutStick = false;
    private bool _hasStick = false;
    [SerializeField] private InputAction _collectAction;
    [SerializeField] private TextMeshProUGUI _collectText;
    [SerializeField] private Item _stickPrefab;
    [SerializeField] private Transform _putPoint;
    [SerializeField] ItemCollector _itemCollector;
    [SerializeField] private ItemData _stickData;

    private void Start()
    {
        UpdateUI();
        _collectAction.Enable();
    }

    void Update()
    {
        if (_canPutStick && _hasStick && _collectAction.WasPressedThisFrame())
        {
            Item stick = Instantiate(_stickPrefab, _putPoint);
            stick.transform.position = _putPoint.position;
            Collider2D stickCollider = stick.GetComponent<Collider2D>();
            stickCollider.isTrigger = false;

            _collectAction.Disable();
            _canPutStick = false;
            _hasStick = false;
            UpdateUI();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _canPutStick = true;
            _hasStick = _itemCollector._itemsNames.Contains(_stickData.ItemName);
            Debug.Log(_hasStick);
            UpdateUI();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            _canPutStick = false;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        string collectText = _canPutStick ? "Нажмите E" : " ";
        _collectText.text = collectText;
    }
}
