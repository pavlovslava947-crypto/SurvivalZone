using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private InputAction _jumpAction;
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpForce = 4f;
    private Animator _playerAnim;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private bool _isGround = false;
    
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();

        _playerAnim = GetComponent<Animator>();

        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
    }

    void Update()
    {
        if( _rb != null)
        {
            float direction = _moveAction.ReadValue<float>();

            _rb.linearVelocity = new Vector2(direction * _moveSpeed, _rb.linearVelocity.y);
            if(direction < 0.1) _spriteRenderer.flipX = true;
            if (direction > 0.1) _spriteRenderer.flipX = false;

            if(_playerAnim != null) _playerAnim.SetFloat("Speed", _rb.linearVelocity.magnitude);

            if(_jumpAction.WasPressedThisFrame() && _isGround)
            {
                if(_rb != null) _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);
                if(_playerAnim != null) _playerAnim.SetTrigger("Jump");
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            _isGround = true;
           if(_playerAnim != null) _playerAnim.SetTrigger("Idle");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            _isGround = false;
        }
    }

    private void OnDestroy()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
    }
}
