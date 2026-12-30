using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

namespace MySample.CharacterCtrl
{
    [CreateAssetMenu(fileName = "new InputReader_Character", menuName = "Input/InputReader_Character")]
    public class InputReader : ScriptableObject, Input_CharacterCtrl.IPlayerActions, Input_CharacterCtrl.IUIActions
    {
        #region Variables
        //Player
        public event UnityAction<Vector2> MoveEvent = delegate { };
        public event UnityAction JumpEvent = delegate { };
        public event UnityAction JumpCanceledEvent = delegate { };

        protected Input_CharacterCtrl _Input;
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            if (_Input == null)
            {
                _Input = new Input_CharacterCtrl();
                _Input.Player.SetCallbacks(this);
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