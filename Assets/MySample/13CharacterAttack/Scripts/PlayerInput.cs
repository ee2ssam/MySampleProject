using UnityEngine;
using System.Collections;

namespace MySample.CharacterAttack
{
    public class PlayerInput : MonoBehaviour
    {
        #region Variables
        public InputReader inputReader;

        //인풋 제어
        [HideInInspector]
        public bool playerControllerInputBlocked;

        //Player
        private Vector2 m_Movement;
        private bool m_Jump;
        private bool m_Attack;

        //Camera
        [SerializeField] private Vector2 m_Look;

        //
        Coroutine m_AttackWaitCoroutine;
        WaitForSeconds m_AttackInputWait;
        const float k_AttackInputDuration = 0.03f;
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

        public bool Attack
        {
            get
            {
                if (playerControllerInputBlocked)
                    return false;

                return m_Attack;
            }
            set { m_Attack = value; }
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
        private void Start()
        {
            //초기화
            m_AttackInputWait = new WaitForSeconds(k_AttackInputDuration);
        }

        private void OnEnable()
        {
            inputReader.MoveEvent += OnMove;
            inputReader.JumpEvent += OnJumpInitiated;
            inputReader.JumpCanceledEvent += OnJumpCanceled;
            inputReader.AttackEvent += OnAttack;

            inputReader.LookEvent += OnLook;
        }

        private void OnDisable()
        {
            inputReader.MoveEvent -= OnMove;
            inputReader.JumpEvent -= OnJumpInitiated;
            inputReader.JumpCanceledEvent -= OnJumpCanceled;
            inputReader.AttackEvent -= OnAttack;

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

        private void OnAttack()
        {
            if (m_AttackWaitCoroutine != null)
                StopCoroutine(m_AttackWaitCoroutine);

            m_AttackWaitCoroutine = StartCoroutine(AttackWait());
        }

        IEnumerator AttackWait()
        {
            Attack = true;

            yield return m_AttackInputWait;

            Attack = false;
        }

        private void OnLook(Vector2 look)
        {
            Look = look;
        }
        #endregion
    }
}