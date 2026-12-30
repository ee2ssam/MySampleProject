using UnityEngine;

namespace MySample.CharacterAttack
{
	public class Damageable : MonoBehaviour
	{
		[Header("Health")]
		[SerializeField] private HealthConfigSO _healthConfigSO;
		[SerializeField] private HealthSO _currentHealthSO;

        [Header("Broadcasting On Channels")]
        [SerializeField] private VoidEventChannelSO _updateHealthUI = default;
        [SerializeField] private DamageEventChannelSO _damageEvent = default;
        [SerializeField] private VoidEventChannelSO _deathEvent = default;

        [Header("Listening To Channels")]
        [SerializeField] private FloatEventChannelSO _restoreHealth = default; //Getting cured when eating food

        [SerializeField] private float invulnerabiltyTime = 0.2f;
        protected float m_timeSinceLastHit = 0.0f;

		public bool IsDead { get; set; }
		public bool IsInvulnerable { get; set; }

        //public event UnityAction OnDie;
		//public event UnityAction<float, GameObject> OnDamage;

		public HealthSO CurrentHealthSO => _currentHealthSO;

        private void Awake()
		{
			//If the HealthSO hasn't been provided in the Inspector (as it's the case for the player),
			//we create a new SO unique to this instance of the component. This is typical for enemies.
			if (_currentHealthSO == null)
			{
				_currentHealthSO = ScriptableObject.CreateInstance<HealthSO>();
				_currentHealthSO.SetMaxHealth(_healthConfigSO.InitialHealth);
				_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
			}
        }

        private void OnEnable()
		{
			if (_restoreHealth != null)
				_restoreHealth.OnEventRaised += Cure;
		}

		private void OnDisable()
		{
			if (_restoreHealth != null)
				_restoreHealth.OnEventRaised -= Cure;
		}

        private void Update()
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

        public void TakeDamage(float damage, GameObject damageSource)
		{
            if (IsDead)
				return;

            if (IsInvulnerable)
                return;

			IsInvulnerable = true;

            _currentHealthSO.InflictDamage(damage);
			Debug.Log($"{gameObject.name} Health: {_currentHealthSO.CurrentHealth}");

            if (_updateHealthUI != null)
                _updateHealthUI.RaiseEvent();

            //if (OnDamage != null)
            //    OnDamage.Invoke(damage, damageSource);
            if (_damageEvent != null)
                _damageEvent.RaiseEvent(damage, damageSource);

            if (_currentHealthSO.CurrentHealth <= 0 && IsDead == false)
			{
				Die();				
			}
		}

		private void Die()
		{
            IsDead = true;

            //if (OnDie != null)
            //    OnDie.Invoke();
			if (_deathEvent != null)
				_deathEvent.RaiseEvent();

			//_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
			//Destroy(gameObject);
        }

		public void Kill()
		{
            TakeDamage(_currentHealthSO.CurrentHealth, null);
		}

		/// <summary>
		/// Called by the StateMachine action ResetHealthSO. Used to revive the Rock critters.
		/// </summary>
		public void Revive()
		{
			_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);

            if (_updateHealthUI != null)
                _updateHealthUI.RaiseEvent();

            IsDead = false;
		}

		/// <summary>
		/// Used for cure events, like eating food. Triggered by an IntEventChannelSO.
		/// </summary>
		public void Cure(float healthToAdd)
		{
			if (IsDead)
				return;

			_currentHealthSO.RestoreHealth(healthToAdd);

            if (_updateHealthUI != null)
                _updateHealthUI.RaiseEvent();
        }
	}
}