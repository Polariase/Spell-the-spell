using SpellSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerController : CharController
    {
        public PlayerInput playerInput;
        public PlayerChantController chant;
        public QuickSlot quickSlot;
        public CheatSheet cheatSheet;
        public bool isCasting;

        private static PlayerController _instance;

        public static PlayerController Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject playerObj = GameObject.FindWithTag("Player");
                    if (playerObj == null)
                    {
                        return null;
                    }
                    _instance = playerObj.GetComponent<PlayerController>();
                }
                return _instance;
            }
            private set { _instance = value; }
        }


        public Vector2 InputDir()
        {
            return playerInput.Player.Move.ReadValue<Vector2>();
        }

        private void Jump(InputAction.CallbackContext context)
        {
            PerformJump(InputDir());
        }

        private void InitInput()
        {
            playerInput.Player.Enable();
            playerInput.Player.Cast.performed += OnCastChange;
            playerInput.Player.Cast.canceled += OnCastChange;
            playerInput.Player.Chant.started += Chant;
            playerInput.Player.Submit.started += Submit;
            playerInput.Player.Exit.started += Exit;
            playerInput.Player.SpacePressed.started += Jump;
            playerInput.Player.SelectSlot1.started += SelectSlot1;
            playerInput.Player.SelectSlot2.started += SelectSlot2;
            playerInput.Player.SelectSlot3.started += SelectSlot3;
            playerInput.Player.SelectSlot4.started += SelectSlot4;
            playerInput.Player.Cheat.started += Cheat;
            //test
            playerInput.Player.Suicide.started += Suicide;
            //test
        }



        private void ClearInput()
        {
            //test
            playerInput.Player.Suicide.started -= Suicide;
            //test
            playerInput.Player.SpacePressed.started -= Jump;
            playerInput.Player.Exit.started -= Exit;
            playerInput.Player.Submit.started -= Submit;
            playerInput.Player.Cast.performed -= OnCastChange;
            playerInput.Player.Cast.canceled -= OnCastChange;
            playerInput.Player.Chant.started -= Chant;
            playerInput.Player.SelectSlot1.started -= SelectSlot1;
            playerInput.Player.SelectSlot2.started -= SelectSlot2;
            playerInput.Player.SelectSlot3.started -= SelectSlot3;
            playerInput.Player.SelectSlot4.started -= SelectSlot4;
            playerInput.Player.Cheat.started -= Cheat;
            playerInput.Player.Disable();
        }

        private void Cheat(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable || anim.Chant || anim.Dead)
                return;
            cheatSheet.Cheat();
        }

        //test
        private void Suicide(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            TakeDamage(new AttackData { damage = 50 });
        }
        //test


        private void SelectSlot1(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            quickSlot.SelectSlot(0);
        }

        private void SelectSlot2(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            quickSlot.SelectSlot(1);
        }

        private void SelectSlot3(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            quickSlot.SelectSlot(2);
        }

        private void SelectSlot4(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            quickSlot.SelectSlot(3);
        }

        private void OnCastChange(InputAction.CallbackContext context)
        {
            if (isDummy || !Controllable)
                return;
            bool isPressed = context.ReadValueAsButton();
            isCasting = isPressed;
        }

        private void Chant(InputAction.CallbackContext context)
        {
            if (!CanAct)
                return;
            anim.SetChant(true);
            chant.StartChant();
        }

        private void Submit(InputAction.CallbackContext context)
        {
            if (isDummy || !anim.Chant || !Controllable)
                return;
            chant.Submit();
        }

        private void Exit(InputAction.CallbackContext context)
        {
            if (anim.Chant)
            {
                chant.EndChant();
            }
        }

        private void Cast()
        {
            if (!CanAct)
                return;
            if (isCasting && quickSlot.CastSelectedSpell())
            {
                anim.SetAttack();
            }
        }

        protected override void SetMoveDir()
        {
            if (CanAct)
                moveDir = InputDir();
        }

        protected override void OnDeathLogic()
        {
            base.OnDeathLogic();
            if (anim.Chant)
            {
                chant.EndChant();
            }
        }

        protected override void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Duplicate PlayerController!");
                Destroy(gameObject);
                return;
            }
            Instance = this;

            base.Awake();
            invLayer = "PlayerInv";
            playerInput = new PlayerInput();
            chant = GetComponent<PlayerChantController>();
        }

        public void SetInputActive(bool active)
        {
            if (active)
            {
                playerInput.Player.Enable();
            }
            else
            {
                playerInput.Player.Disable();
                moveDir = Vector2.zero;
                isCasting = false;
            }
        }

        public void ForceResetState()
        {
            moveDir = Vector2.zero;
            if (anim.Chant)
            {
                chant.EndChant();
            }
            anim.SetMove(false);
            anim.SetDead(false);
            anim.SetChant(false);
            anim.SetJump(false);
            ResetLayerAndPhysics();
            isCasting = false;
        }

        protected void OnEnable()
        {
            InitInput();
        }


        void OnDisable()
        {
            ClearInput();
        }


        protected override void OnUpdateLogic()
        {
            Cast();
        }
    }
}
