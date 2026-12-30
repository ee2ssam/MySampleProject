using UnityEngine;

namespace MySample.DamageSystem
{
    public class PalyerDamageable : Damageable
    {
        [Header("Broadcasting On Channels")]
        [SerializeField] protected VoidEventChannelSO _updateHealthUI = default;
        [SerializeField] protected DamageEventChannelSO _damageEvent = default;
        [SerializeField] protected VoidEventChannelSO _deathEvent = default;

        [Header("Listening To Channels")]
        [SerializeField] protected FloatEventChannelSO _restoreHealth = default; //Getting cured when eating food
        
        //public event UnityAction OnDie;
        //public event UnityAction<float, GameObject> OnDamage;

        protected void Awake()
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

        protected void OnEnable()
        {
            if (_restoreHealth != null)
                _restoreHealth.OnEventRaised += Cure;
        }

        protected void OnDisable()
        {
            if (_restoreHealth != null)
                _restoreHealth.OnEventRaised -= Cure;
        }
        protected override void TakeDamage(float damage, GameObject damageSource)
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

        protected override void Die()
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
        protected override void Cure(float healthToAdd)
        {
            if (IsDead)
                return;

            _currentHealthSO.RestoreHealth(healthToAdd);

            if (_updateHealthUI != null)
                _updateHealthUI.RaiseEvent();
        }
    }
}