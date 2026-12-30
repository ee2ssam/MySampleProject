using UnityEngine;

namespace MySample.AI_Generic
{
    public class DeathState : State<Enemy>
    {
        #region Variables
        private Animator m_Animator;

        //애니메이션 파라미터        
        readonly int m_HashDeath = Animator.StringToHash("Death");
        #endregion

        //상태 초기화, 초기값 설정
        public override void OnInitialize()
        {
            //참조
            m_Animator = context.GetComponent<Animator>();
        }

        //공격 상태 시작하기
        public override void OnEnter()
        {
            m_Animator.SetTrigger(m_HashDeath);
        }

        public override void OnUpdate(float deltaTime)
        {
            
        }
    }
}
