using UnityEngine;

namespace MySample.CharacterCtrl
{
    public class PlayerInput : MonoBehaviour
    {
        #region Variables
        public InputReader inputReader;

        //인풋 제어
        [HideInInspector]
        public bool playerControllerInputBlocked;

        //Move
        [SerializeField] private Vector2 m_Movement;
        private bool m_Jump;
        #endregion

        #region Property
        public Vector2 Movement
        {
            get
            {
                if (playerControllerInputBlocked)
                    return Vector2.zero;

                return m_Movement;
            }
            private set { m_Movement = value; }
        }

        public bool Jump
        {
            get
            {
                if (playerControllerInputBlocked)
                    return false;

                return m_Jump;
            }
            private set { m_Jump = value; }
        }
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            inputReader.MoveEvent += OnMove;
            inputReader.JumpEvent += OnJumpInitiated;
            inputReader.JumpCanceledEvent += OnJumpCanceled;
        }

        private void OnDisable()
        {
            inputReader.MoveEvent -= OnMove;
            inputReader.JumpEvent -= OnJumpInitiated;
            inputReader.JumpCanceledEvent -= OnJumpCanceled;
        }
        #endregion

        #region Custom Method
        //---- EVENT LISTENERS ----
        private void OnMove(Vector2 movement)
        {
            Movement = movement;
        }

        private void OnJumpInitiated()
        {
            Jump = true;
        }

        private void OnJumpCanceled()
        {
            Jump = false;
        }
        #endregion
    }
}