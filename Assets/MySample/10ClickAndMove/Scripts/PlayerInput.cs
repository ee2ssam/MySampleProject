using UnityEngine;
using UnityEngine.InputSystem;

namespace MySample.ClickAndMove
{
    public class PlayerInput : MonoBehaviour
    {
        #region Variables
        public InputReader inputReader;

        //인풋 제어
        [HideInInspector]
        public bool playerControllerInputBlocked;

        //Player
        private bool m_Click;
        private Vector2 m_MousePosition;
        #endregion

        #region Property
        public bool Click
        {
            get
            {
                /*if (playerControllerInputBlocked)
                    return false;*/

                return m_Click;
            }
            set { m_Click = value; }
        }

        public Vector2 MousePosition
        {
            get
            {
                /*if (playerControllerInputBlocked)
                    return Vector2.zero;*/

                return m_MousePosition;
            }
            private set { m_MousePosition = value; }
        }
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {   
            inputReader.ClickEvent += OnClickInitiated;
        }

        private void OnDisable()
        {
            inputReader.ClickEvent -= OnClickInitiated;
        }
        #endregion

        #region Custom Method
        //---- EVENT LISTENERS ----
        private void OnClickInitiated()
        {
            Click = true;
            MousePosition = Mouse.current.position.ReadValue();
            Debug.Log("OnClickInitiated");
        }
        #endregion
    }
}