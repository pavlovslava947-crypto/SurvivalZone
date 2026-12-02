using Unity.VisualScripting;
using UnityEngine;

public class PropellerMovement : MonoBehaviour
{
    [SerializeField] private Transform _onePoint;
    [SerializeField] private Transform _twoPoint;
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _damage = 35f;
    [SerializeField] private float _maxTime = 1.5f;
    private float _timer;
    private bool _toggle = false;

    private void Start()
    {
        _timer = _maxTime;
    }

    void Update()
    {
        if (_onePoint != null && _twoPoint != null)
        {
            Transform targetPoint = _toggle ? _onePoint : _twoPoint;

            transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, _speed * Time.deltaTime);

            if(Vector2.Distance(transform.position, targetPoint.position) <= 0.001)
            {
                _toggle = !_toggle;
            }
        }

        if(_timer > 0)
        {
            _timer -= Time.deltaTime;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.collider.TryGetComponent<IDamageble>(out var damageble))
        {
            if(_timer <= 0)
            {
                damageble.TakeDamage(_damage);
                _timer = _maxTime;
            }
        }
    }
}
