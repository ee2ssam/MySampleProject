using UnityEngine;
using UnityEngine.AI;

namespace MySample.ClickAndMove
{
    public class PlayerControllerAgent : MonoBehaviour
    {
        #region Variables        
        protected PlayerInput m_Input;             // Reference used to determine how Ellen should move.
        protected CharacterController m_CharCtrl;      // Reference used to actually move Ellen.
        protected Animator m_Animator;                 // Reference used to make decisions based on Ellen's current animation and to set parameters.
        protected Camera m_Camera;
        protected NavMeshAgent m_Agent;

        [SerializeField] protected LayerMask groundLayerMask;

        public GameObject clickEffectPrefab;
        private GameObject m_EffectObject = null;

        protected bool IsMoveInput
        {
            get { return !Mathf.Approximately(m_Agent.velocity.sqrMagnitude, 0f); }
        }

        //Parameter
        readonly int m_HashForwardSpeed = Animator.StringToHash("ForwardSpeed");
        readonly int m_HashInputDetected = Animator.StringToHash("InputDetected");
        #endregion

        private void Awake()
        {
            //참조
            m_Input = GetComponent<PlayerInput>();
            m_Animator = GetComponent<Animator>();
            m_CharCtrl = GetComponent<CharacterController>();

            m_Camera = Camera.main;
            m_Agent = GetComponent<NavMeshAgent>();
            m_Agent.updatePosition = false;
            m_Agent.updateRotation = true;
        }

        private void FixedUpdate()
        {
            InputMovement();
            TimeoutToIdle();
        }

        private void OnAnimatorMove()
        {
            //캐릭터 위치 보정 - 
            Vector3 position = m_Agent.nextPosition;
            m_Animator.rootPosition = position;
            transform.position = position;

            //캐릭터컨트롤러를 이용하여 이동
            if (m_Agent.remainingDistance > m_Agent.stoppingDistance)
            {
                m_CharCtrl.Move(m_Agent.velocity * Time.deltaTime);
            }
            else
            {
                //도착 판정
                m_CharCtrl.Move(Vector3.zero);

                if (m_EffectObject != null)
                    Destroy(m_EffectObject);
            }
            m_Animator.SetFloat(m_HashForwardSpeed, m_Agent.velocity.magnitude);
        }

        void InputMovement()
        {
            if (m_Input.Click)
            {                
                //좌표얻어온다
                Ray ray = m_Camera.ScreenPointToRay(m_Input.MousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, 100, groundLayerMask))
                {
                    m_Agent.SetDestination(hit.point);
                    OnClickEffect(hit.point);
                }

                m_Input.Click = false;
            }
        }

        void TimeoutToIdle()
        {
            bool inputDetected = IsMoveInput;
            m_Animator.SetBool(m_HashInputDetected, inputDetected);
        }

        private void OnClickEffect(Vector3 effPosition)
        {
            if (clickEffectPrefab == null)
                return;

            if(m_EffectObject != null)
                Destroy(m_EffectObject);

            m_EffectObject = Instantiate(clickEffectPrefab, effPosition + new Vector3(0f, 0.1f, 0f), 
                    clickEffectPrefab.transform.rotation);
        }
    }
}
