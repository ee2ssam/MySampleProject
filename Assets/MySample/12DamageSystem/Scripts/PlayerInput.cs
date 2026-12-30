using UnityEngine;

namespace MySample.DamageSystem
{
    public class PlayerInput : MonoBehaviour
    {
        #region Variables
        public InputReader inputReader;

        //인풋 제어
        [HideInInspector]
        public bool playerControllerInputBlocked;

        //Player
        [SerializeField] private Vector2 m_Movement;
        private bool m_Jump;

        //Camera
        [SerializeField] private Vector2 m_Look;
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
            set { m_Jump = value; }
        }

        public Vector2 Look
        {
            get
            {
                if (playerControllerInputBlocked)
                    return Vector2.zero;

                return m_Look;
            }
            private set { m_Look = value; }
        }
        #endregion

        #region Unity Event Method
        private void OnEnable()
        {
            inputReader.MoveEvent += OnMove;
            inputReader.JumpEvent += OnJumpInitiated;
            inputReader.JumpCanceledEvent += OnJumpCanceled;

            inputReader.LookEvent += OnLook;
        }

        private void OnDisable()
        {
            inputReader.MoveEvent -= OnMove;
            inputReader.JumpEvent -= OnJumpInitiated;
            inputReader.JumpCanceledEvent -= OnJumpCanceled;

            inputReader.LookEvent -= OnLook;
        }
        #endregion

        #region Custom Method
        //---- EVENT LISTENERS ----
        private void OnMove(Vector2 movement)
        {
            Movement = movement;
            //Movement = new Vector2(0f, movement.y);
        }

        private void OnJumpInitiated()
        {
            Jump = true;
        }

        private void OnJumpCanceled()
        {
            Jump = false;
        }

        private void OnLook(Vector2 look)
        {
            Look = look;
        }
        #endregion
    }
}