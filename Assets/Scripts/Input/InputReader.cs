using System;
using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "InputReader", menuName = "Scriptable Objects/InputReader")]
public class InputReader : ScriptableObject, PlayerControls.IPlayerActions
{
    private PlayerControls _playerControls;

    private void OnEnable()
    {
        
        if(_playerControls == null)
        {
            _playerControls = new PlayerControls();

            _playerControls.Player.SetCallbacks(this);

            EnablePlayer();
        }
    }

    private void OnDisable()
    {
        DisablePlayer();
    }

    public void EnablePlayer()
    {
        _playerControls.Player.Enable();
    }

    public void DisablePlayer()
    {
        _playerControls.Player.Disable();
    }

    public event Action JumpPressedEvent;
    public event Action JumpReleasedEvent;


    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started)
        {
            JumpPressedEvent?.Invoke();
        }
        if(context.phase == InputActionPhase.Canceled)
        {
            JumpReleasedEvent?.Invoke();
        }
    }
}
