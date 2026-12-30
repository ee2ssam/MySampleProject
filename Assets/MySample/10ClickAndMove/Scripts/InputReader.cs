using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MySample.ClickAndMove
{
    [CreateAssetMenu(fileName = "new InputReader_ClickNMove", menuName = "Input/InputReader_ClickNMvove")]
    public class InputReader : ScriptableObject, Input_ClickAndMove.IPlayerActions, Input_ClickAndMove.IUIActions
    {
        #region Variables
        //Player
        public event UnityAction ClickEvent = delegate { };

        protected Input_ClickAndMove _Input;
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            if (_Input == null)
            {
                _Input = new Input_ClickAndMove();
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
        public void OnClick(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
                ClickEvent.Invoke();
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