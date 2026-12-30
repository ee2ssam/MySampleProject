using UnityEngine;

namespace MySample.AI
{
    public class DeathState : State
    {
        #region Variables
        private Animator m_Animator;

        //애니메이션 파라미터        
        readonly int m_HashDeath = Animator.StringToHash("IsDeath");
        #endregion

        //상태 초기화, 초기값 설정
        public override void OnInitialize()
        {
            //참조
            m_Animator = enemy.GetComponent<Animator>();
        }

        //공격 상태 시작하기
        public override void OnEnter()
        {
            m_Animator.SetBool(m_HashDeath, true);
        }

        public override void OnUpdate(float deltaTime)
        {
            
        }
    }
}
