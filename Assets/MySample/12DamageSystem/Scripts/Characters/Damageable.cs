using UnityEngine;

namespace MySample.DamageSystem
{
	public abstract class Damageable : MonoBehaviour
	{
        protected abstract void TakeDamage(float damage, GameObject damageSource);
        protected abstract void Die();
        protected abstract void Cure(float healthToAdd);


        [Header("Health")]
		[SerializeField] protected HealthConfigSO _healthConfigSO;
		protected HealthSO _currentHealthSO;

        [SerializeField] protected float invulnerabiltyTime = 0.2f;
        protected float m_timeSinceLastHit = 0.0f;

		public bool IsDead { get; set; }
		public bool IsInvulnerable { get; set; }

		public HealthSO CurrentHealthSO => _currentHealthSO;

        protected void Update()
        {
            if (IsDead)
                return;

            if (IsInvulnerable)
            {
                m_timeSinceLastHit += Time.deltaTime;
                if (m_timeSinceLastHit > invulnerabiltyTime)
                {
                    IsInvulnerable = false;
                    m_timeSinceLastHit = 0.0f;
                }
            }
        }
	}
}