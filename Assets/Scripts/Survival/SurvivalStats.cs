using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Survival
{
    public sealed class SurvivalStats : NetworkBehaviour
    {
        public NetworkVariable<float> Health = new(100f);
        public NetworkVariable<float> Hunger = new(100f);
        public NetworkVariable<float> Thirst = new(100f);
        public NetworkVariable<float> Stamina = new(100f);

        [SerializeField] private float hungerDrainPerMinute = 4f;
        [SerializeField] private float thirstDrainPerMinute = 6f;
        [SerializeField] private float staminaRegenPerSecond = 12f;

        private void Update()
        {
            if (!IsServer)
            {
                return;
            }

            Hunger.Value = Mathf.Max(0f, Hunger.Value - hungerDrainPerMinute / 60f * Time.deltaTime);
            Thirst.Value = Mathf.Max(0f, Thirst.Value - thirstDrainPerMinute / 60f * Time.deltaTime);
            Stamina.Value = Mathf.Min(100f, Stamina.Value + staminaRegenPerSecond * Time.deltaTime);

            if (Hunger.Value <= 0f || Thirst.Value <= 0f)
            {
                ApplyDamage(8f * Time.deltaTime);
            }
        }

        public void ApplyDamage(float amount)
        {
            if (!IsServer || amount <= 0f)
            {
                return;
            }

            Health.Value = Mathf.Max(0f, Health.Value - amount);
            if (Health.Value <= 0f)
            {
                Respawn();
            }
        }

        public bool SpendStamina(float amount)
        {
            if (!IsServer || Stamina.Value < amount)
            {
                return false;
            }

            Stamina.Value -= amount;
            return true;
        }

        public void Eat(float nutrition)
        {
            if (IsServer)
            {
                Hunger.Value = Mathf.Min(100f, Hunger.Value + nutrition);
            }
        }

        private void Respawn()
        {
            Health.Value = 100f;
            Hunger.Value = 75f;
            Thirst.Value = 75f;
            transform.position = new Vector3(Random.Range(-18f, 18f), 2f, Random.Range(-18f, 18f));
        }
    }
}
