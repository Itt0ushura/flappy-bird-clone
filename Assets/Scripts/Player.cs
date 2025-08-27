using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D _rb;

    [SerializeField] private InputReader _reader;

    [SerializeField] private float _movementSpeed;

    [SerializeField] private float _jumpForce; //итоговая высота прыжка
    [SerializeField] private float _maxJumpForce; //потолок по высоте прыжка

    [SerializeField] private float _jumpStrength; //число, накопившееся за зажатие
    private bool isHoldingJump;
    
    [SerializeField] private List<Collider2D> _groundCheck;

    private void Start()
    {
        _rb = gameObject.GetComponent<Rigidbody2D>();
        _reader.JumpPressedEvent += HandleJump;
        _reader.JumpReleasedEvent += HandleJumpCancelled;
    }

    private void Update()
    {
        JumpAccumulation();
    }

    private void FixedUpdate()
    {
        Run();
        Jump();
    }

    private void Run()
    {
        _rb.linearVelocityX = _movementSpeed;
    }

    //all that related to jumping
    private void HandleJump()
    {
        isHoldingJump = true;
    }

    private void HandleJumpCancelled()
    {
        isHoldingJump = false;
    }

    private void Jump()
    {
        if (!isHoldingJump)
        {
            _rb.AddForce(new Vector2(0, _jumpForce), ForceMode2D.Impulse);

            _jumpForce = 0;
        }
    }

    private void JumpAccumulation()
    {
        if (isHoldingJump && CanJump())
        {
            _jumpForce += _jumpStrength * Time.deltaTime;

            if (_jumpForce > _maxJumpForce)

                _jumpForce = _maxJumpForce;

            return;
        }
    }
    public bool CanJump()
    {
        return _groundCheck.Count > 0;
    }
    
    //ground check with trigger collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        _groundCheck.Add(other);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _groundCheck.Remove(other);
    }
}
