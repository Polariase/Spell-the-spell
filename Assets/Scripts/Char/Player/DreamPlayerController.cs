using Player;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

public class DreamPlayerController : CharController
{
    public static DreamPlayerController Instance { get; private set; }

    private PlayerInput _inputActions;
    public override bool Controllable => true||GameManager.Instance.CurrentState == GameState.Dream;
    public SegmentEntity currentInteraction;

    protected override void Awake()
    {
        if(Instance!=null)
        {
            Destroy(this);
            return;
        }
        base.Awake();
        _inputActions = new PlayerInput();
        originalLayer = "Dream";
        invLayer = "Dream";
        Instance = this;
        if(PlayerController.Instance != null)
        {
            sprite.sprite = PlayerController.Instance.sprite.sprite;
            nature = PlayerController.Instance.nature;
            race = PlayerController.Instance.race;
        }
    }

    protected void OnEnable()
    {
        if (PlayerController.Instance != null)
        {
            sprite.sprite = PlayerController.Instance.sprite.sprite;
            nature = PlayerController.Instance.nature;
            race = PlayerController.Instance.race;
        }
        _inputActions.DreamPlayer.Enable();
        _inputActions.DreamPlayer.Interact.started += OnInteract;
    }

    private void OnDisable()
    {
        _inputActions.DreamPlayer.Interact.started -= OnInteract;
        _inputActions.DreamPlayer.Disable();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (currentInteraction != null)
        {
            currentInteraction.OnInteract();
        }
        else
        {
            DreamUIManager.Instance.TryCloseDetail();
        }
    }

    protected override void SetMoveDir()
    {
        moveDir = _inputActions.DreamPlayer.Move.ReadValue<Vector2>() * 3f;
    }

    public override HitResult TakeDamage(in AttackData data)
    {
        return new HitResult
        {
            damageDealt = 0,
            target = this,
            targetDied = false
        };
    }
}
