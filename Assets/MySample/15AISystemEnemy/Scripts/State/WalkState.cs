using UnityEngine;
using UnityEngine.AI;

namespace MySample.AI
{
    public class WalkState : State
    {
        #region Variables
        private Animator m_Animator;
        private NavMeshAgent m_Agent;

        //애니메이션 파라미터
        readonly int m_HashForwardSpeed = Animator.StringToHash("ForwardSpeed");
        #endregion

        //상태 초기화, 초기값 설정
        public override void OnInitialize()
        {
            //참조
            m_Animator = enemy.GetComponent<Animator>();
            m_Agent = enemy.GetComponent<NavMeshAgent>();
        }

        //대기 상태 시작하기
        public override void OnEnter()
        {
            if (m_Agent != null)
                m_Agent.enabled = true;

            if (enemy.Target)
            {
                m_Agent.stoppingDistance = 1.5f;
                m_Agent.SetDestination(enemy.Target.position);
            }
        }

        public override void OnUpdate(float deltaTime)
        {
            if (enemy.Target)
            {
                if(enemy.IsAttackable)
                {
                    stateMachine.ChangeState(typeof(AttackState));    
                }
                else
                {
                    m_Agent.SetDestination(enemy.Target.position);

                    //애니메이션 변경
                    m_Animator.SetFloat(m_HashForwardSpeed, m_Agent.velocity.magnitude);
                }
            }
            else
            {
                stateMachine.ChangeState(typeof(IdleState));
            }
        }

        public override void OnExit()
        {
            if (m_Agent != null)
                m_Agent.enabled = true;

            //m_Agent 길찾기 초기화
            m_Agent.ResetPath();
        }
    }
}
