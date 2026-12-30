
namespace MySample.AI_Generic
{
    /// <summary>
    /// 적 상태를 관리하는 클래스, 모든 상태의 부모 추상 클래스
    /// 속성: 현재 상태가 등록되어 있는 상태머신, 상태머신을 소유주
    /// 기능: 상태를 셋팅, 상태 초기화, 상태 들어가기, 상태 업데이트, 상태 나가기
    /// </summary>
    public abstract class State<T>
    {
        #region Variables        
        protected StateMachine<T> stateMachine;    //현재 상태가 등록되어 있는 상태머신
        protected T context;                  //상태머신을 소유주
        #endregion

        //생성자
        public State() { }

        //상태를 셋팅: 상태 머신에 등록할때 T, stateMachine 를 가져와서 셋팅
        public void SetMachineAndContext(StateMachine<T> stateMachine, T context)
        {
            this.stateMachine = stateMachine;
            this.context = context;

            //상태 초기화
            OnInitialize();
        }

        public virtual void OnInitialize() { }  //상태 초기화, 1회 호출
        public virtual void OnEnter() { }       //상태 들어가기, 1회 호출
        public abstract void OnUpdate(float deltaTime);        //상태 업데이트: 추상메서드, 강제로 구현, 매 프레임 호출
        public virtual void OnExit() { }        //상태 나가기, 1회 호출
    }
}
