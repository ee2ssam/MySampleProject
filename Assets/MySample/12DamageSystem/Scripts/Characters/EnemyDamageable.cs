using UnityEngine;
using UnityEngine.Events;

namespace MySample.DamageSystem
{
    public class EnemyDamageable : Damageable
    {        
        public event UnityAction OnDie;
        public event UnityAction<float, GameObject> OnDamage;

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

        protected override void TakeDamage(float damage, GameObject damageSource)
        {
            if (IsDead)
                return;

            if (IsInvulnerable)
                return;

            IsInvulnerable = true;

            _currentHealthSO.InflictDamage(damage);
            Debug.Log($"{gameObject.name} Health: {_currentHealthSO.CurrentHealth}");

            if (OnDamage != null)
                OnDamage.Invoke(damage, damageSource);

            if (_currentHealthSO.CurrentHealth <= 0 && IsDead == false)
            {
                Die();
            }
        }

        protected override void Die()
        {
            IsDead = true;

            if (OnDie != null)
                OnDie.Invoke();

            //_currentHealthSO.SetCurrentHealth(_healthConfigSO.InitialHealth);
            //Destroy(gameObject);
        }
        /// <summary>
        /// Used for cure events, like eating food. Triggered by an IntEventChannelSO.
        /// </summary>
        protected override void Cure(float healthToAdd)
        {
            if (IsDead)
                return;

            _currentHealthSO.RestoreHealth(healthToAdd);
        }
    }
}