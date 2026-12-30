using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MySample.CharacterAttack
{
    [CreateAssetMenu(fileName = "new InputReader_Attack", menuName = "Input/InputReader_Attack")]
    public class InputReader : ScriptableObject, Input_CharacterAttack.IPlayerActions, Input_CharacterAttack.ICMActions, Input_CharacterAttack.IUIActions
    {
        #region Variables
        //Player
        public event UnityAction<Vector2> MoveEvent = delegate { };
        public event UnityAction JumpEvent = delegate { };
        public event UnityAction JumpCanceledEvent = delegate { };

        public event UnityAction AttackEvent = delegate { };

        //CM
        public event UnityAction<Vector2> LookEvent = delegate { };        

        protected Input_CharacterAttack _Input;
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            if (_Input == null)
            {
                _Input = new Input_CharacterAttack();
                _Input.Player.SetCallbacks(this);
                _Input.CM.SetCallbacks(this);
                _Input.UI.SetCallbacks(this);
            }

            EnablePlayerInput();
        }

        private void OnDisable()
        {
            DisableAllInput();
        }
        #endregion

        #region Input Action Controll
        public void EnablePlayerInput()
        {
            DisableAllInput();

            _Input.Player.Enable();
            _Input.CM.Enable();
        }

        public void EnableUIInput()
        {
            DisableAllInput();

            _Input.UI.Enable();
        }

        /*public void EnablePauseUIInput()
        {
            DisableAllInput();

            _Input.UI.Enable();
        }*/

        public void DisableAllInput()
        {
            _Input.Player.Disable();
            _Input.CM.Disable();
            _Input.UI.Disable();
        }
        #endregion

        #region Action Maps - Player
        public void OnMove(InputAction.CallbackContext context)
        {
            MoveEvent.Invoke(context.ReadValue<Vector2>());
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
                JumpEvent.Invoke();

            if (context.phase == InputActionPhase.Canceled)
                JumpCanceledEvent.Invoke();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
                AttackEvent.Invoke();
        }
        #endregion

        #region Action Maps - CM
        public void OnLook(InputAction.CallbackContext context)
        {
            LookEvent.Invoke(context.ReadValue<Vector2>());
        }

        public void OnZoom(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnFreeLook(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }
        #endregion

        #region Action Maps - UI
        public void OnSubmit(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }

        public void OnCancel(InputAction.CallbackContext context)
        {
            //throw new System.NotImplementedException();
        }
        #endregion

    }
}