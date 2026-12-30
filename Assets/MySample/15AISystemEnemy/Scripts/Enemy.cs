using MySample.AI_Generic;
using MySample.WeaponSystem;
using System.Collections;
using UnityEngine;

namespace MySample.AI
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
        protected EnemyDamageable m_Damageable;
        public MeleeWeapon meleeWeapon;                  // Reference used to (de)activate the staff when attacking.

        //상태를 관리하는 상태머신
        protected StateMachine stateMachine;

        //공격 가능 범위
        [SerializeField]
        private float attackRange = 2.0f;

        //공격 데미지 값
        [SerializeField]
        private float attackDamage = 20f;

        //회전 속도
        private float rotateSpeed = 5f;
        // 넉백 설정
        [SerializeField]
        private float knockbackForce = 0.5f;
        [SerializeField]
        private float knockbackDuration = 0.2f;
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
            m_Damageable = this.GetComponent<EnemyDamageable>();
        }

        protected virtual void OnEnable()
        {
            //데미지
            m_Damageable.OnDamage += Damaged;
            m_Damageable.OnDie += Die;
        }

        protected virtual void OnDisable()
        {
            //데미지
            m_Damageable.OnDamage -= Damaged;
            m_Damageable.OnDie -= Die;
        }

        protected virtual void Start()
        {
            //상태머신 생성 및 상태 등록
            stateMachine = new StateMachine(this, new IdleState());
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
        public State ChangeState(System.Type newType)
        {
            return stateMachine.ChangeState(newType);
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

        private void Damaged(float damage, GameObject damageSource)
        {
            Animator m_Animator = GetComponent<Animator>();
            m_Animator.SetTrigger("Hurt");

            // 넉백: 데미지 근원 방향으로 밀어냄
            if (damageSource != null)
            {
                //Vector3 dir = (transform.position - damageSource.transform.position).normalized;
                Vector3 dir = -transform.forward;
                Vector3 displacement = dir * knockbackForce;
                StartCoroutine(KnockbackRoutine(displacement, knockbackDuration));
            }
            
            ChangeState(typeof(IdleState));
        }

        private IEnumerator KnockbackRoutine(Vector3 displacement, float duration)
        {
            // Try Rigidbody first
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddForce(displacement, ForceMode.Impulse);
                yield break;
            }

            // If we have a NavMeshAgent, disable it while applying knockback
            var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (agent != null)
                agent.enabled = false;

            CharacterController cc = GetComponent<CharacterController>();
            float elapsed = 0f;
            // Move over time, dampening the movement
            while (elapsed < duration)
            {
                float t = 1f - (elapsed / duration);
                Vector3 move = displacement * t * Time.deltaTime / duration;
                if (cc != null)
                    cc.Move(move);
                else
                    transform.position += move;

                elapsed += Time.deltaTime;
                yield return null;
            }

            if (agent != null)
                agent.enabled = true;
        }

        private void Die()
        {
            ChangeState(typeof(DeathState));
            //m_Respawning = true;
            m_Damageable.IsInvulnerable = true;
        }
        #endregion
    }
}