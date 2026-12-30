using UnityEngine;
using MySample.WeaponSystem;
using MySample.AI;

namespace MySample.AI_Generic
{
    /// <summary>
    /// 적을 관리하는 클래스, 적 클래스들의 부모 클래스
    /// 속성: 상태머신
    /// 기능: 상태변경, 
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        #region Variables
        //참조
        protected DetectionModule m_DetectionModule;
        public MeleeWeapon meleeWeapon;                  // Reference used to (de)activate the staff when attacking.

        //상태를 관리하는 상태머신
        protected StateMachine<Enemy> stateMachine;

        //공격 가능 범위
        [SerializeField]
        private float attackRange = 2.0f;

        //공격 데미지 값
        [SerializeField]
        private float attackDamage = 20f;

        //회전 속도
        private float rotateSpeed = 5f;
        #endregion

        #region Property
        public Transform Target => m_DetectionModule.Target;

        //공격 가능 범위
        public float AttackRange => attackRange;
        //공격 지연 시간
        public float AttackDelay { get; set; }
        //공격 가능 여부
        public bool IsAttackable
        {
            get
            {
                if (Target)
                {
                    float distance = Vector3.Distance(transform.position, Target.position);
                    return (distance <= AttackRange);
                }
                else
                {
                    return false;
                }
            }
        }
        #endregion

        #region Unity Event Method
        protected virtual void Awake()
        {
            //참조
            m_DetectionModule = this.GetComponent<DetectionModule>();
        }

        protected virtual void OnEnable()
        {
            //데미지      
        }

        protected virtual void OnDisable()
        {
            //데미지
            
        }

        protected virtual void Start()
        {
            //상태머신 생성 및 상태 등록
            stateMachine = new StateMachine<Enemy>(this, new IdleState());
            stateMachine.RegisterState(new WalkState());
            stateMachine.RegisterState(new AttackState());
            stateMachine.RegisterState(new DeathState());
            //상속받은 후 추가로 새로운 상태 등록 가능

            //초기화
            AttackDelay = 2f;
            meleeWeapon.SetOwner(this.gameObject);
        }

        protected virtual void Update()
        {
            //상태머신의 업데이트가 현재 상태의 업데이트를 실행
            stateMachine.Update(Time.deltaTime);
        }
        #endregion

        #region Custom Method
        //상태 변경
        public R ChangeState<R>() where R : State<Enemy>
        {
            return (R)stateMachine.ChangeState<R>();
        }

        //타겟을 바라본다
        public void FaceToTarget()
        {
            if (Target == null)
                return;

            //방향을 구하고 그 방향으로 회전
            Vector3 direction = (Target.position - transform.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation,
                Time.deltaTime * rotateSpeed);
        }

        //공격 애니메이션 프레임에서 자동으로 데미지 준다
        /*public void CheckDamage()
        {
            if (Target == null)
                return;

            Damageable damageable = Target.GetComponent<Damageable>();

            if (damageable)
            {
                Debug.Log($"Take Damage: {attackDamage}");
                damageable.TakeDamage(attackDamage);

                *//*//데미지 데이터 구성
                Damageable.DamamgeMessage data;

                data.amount = attackDamage;
                data.damager = this;
                data.direction = Vector3.zero;
                data.damageSource = Vector3.zero;
                data.thorwing = false;
                data.stopCamera = false;

                damageable.TakeDamage(data);*//*
            }
        }*/

        public void MeleeAttackStart(int throwing = 0)
        {
            meleeWeapon.StartAttack(throwing != 0);
            //m_InAttack = true;
        }

        // This is called by an animation event when Ellen finishes swinging her staff.
        public void MeleeAttackEnd()
        {
            meleeWeapon.EndAttack();
            //m_InAttack = false;
        }
        #endregion
    }
}