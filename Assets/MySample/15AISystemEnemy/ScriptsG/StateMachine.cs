using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.Events;

namespace MySample.AI_Generic
{
    /// <summary>
    /// 적 상태들을 관리하는 클래스, 봉인 클래스
    /// 속성: 상태들을 저장하는 변수(Dictionary), 상태머신 소유주, 현재 상태
    /// 기능: 상태 머신에 상태를 등록, 현재 상태 업데이트, 상태 변경, 
    /// </summary>
    public sealed class StateMachine<T>
    {
        #region Variables
        private T context;    //이 상태머신을 가지고 있는 주인, 상태머신 소유주, 전용

        //상태들을 저장하는 변수
        private Dictionary<System.Type, State<T>> states = new Dictionary<System.Type, State<T>>();

        private State<T> m_CurrentState;   //현재 상태
        private State<T> m_PreviousState;  //이전 상태

        private float m_ElapseTime = 0f;  //현재 상태가 진행된 누적 시간 카운팅

        //event
        //public UnityAction OnChangedState;
        #endregion

        #region Property
        public State<T> CurrentState => m_CurrentState;
        public State<T> PreviousState => m_PreviousState;
        public float ElapseTime => m_ElapseTime;
        #endregion


        //생성자, 매개변수 Animal(소유주), State(초기 상태)
        public StateMachine(T context, State<T> initialState)
        {
            //소유주 저장
            this.context = context;

            //초기값 설정: 초기 상태 등록
            RegisterState(initialState);

            //현재 상태로 초기화
            m_CurrentState = initialState;
            m_CurrentState.OnEnter();
            m_ElapseTime = 0f;

            Debug.Log($"{initialState} 상태로 처음 시작");
        }

        //상태를 머신에 등록
        public void RegisterState(State<T> state)
        {
            //상태 셋팅
            state.SetMachineAndContext(this, context);
            //상태 저장
            states[state.GetType()] = state;
        }

        //현재 상태 업데이트
        public void Update(float deltaTime)
        {
            m_ElapseTime += deltaTime;
            m_CurrentState.OnUpdate(deltaTime);
        }

        //상태 변경
        public State<T> ChangeState<R>() where R : State<T>
        {
            //상태로 부터 key값 받아온다
            var newType = typeof(R);
            //현재 상태 체크
            if (m_CurrentState.GetType() == newType)
            {
                //동일한 상태로 변경 시도하면 상태 변경하지 않는다
                return m_CurrentState;
            }

            //현재 상태 나가기
            if (m_CurrentState != null)
            {
                m_CurrentState.OnExit();
            }

            //현재 상태로 새로운 상태 변경
            m_PreviousState = m_CurrentState;
            m_CurrentState = states[newType];

            //새로운 상태 들어가기
            m_CurrentState.OnEnter();
            m_ElapseTime = 0f;          //상태 누적 시간 초기화

            // Fire the changed event if we hav a listener
            /*if (OnChangedState != null)
            {
                OnChangedState.Invoke();
            }*/

            return m_CurrentState;
        }
    }
}
