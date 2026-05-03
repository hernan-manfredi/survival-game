using DinoSurvival.Survival;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.AI
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DinosaurAI : NetworkBehaviour
    {
        [SerializeField] private DinosaurType type = DinosaurType.Raptor;
        [SerializeField] private float detectionRadius = 24f;
        [SerializeField] private float attackRange = 2.4f;
        [SerializeField] private float damage = 16f;
        [SerializeField] private float moveSpeed = 4f;
        [SerializeField] private float health = 80f;

        private Rigidbody body;
        private float nextAttackTime;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
        }

        public void Configure(DinosaurType dinosaurType)
        {
            type = dinosaurType;
            switch (type)
            {
                case DinosaurType.Raptor:
                    health = 60f;
                    damage = 12f;
                    moveSpeed = 6f;
                    break;
                case DinosaurType.Triceratops:
                    health = 180f;
                    damage = 24f;
                    moveSpeed = 3.2f;
                    break;
                case DinosaurType.Stegosaurus:
                    health = 130f;
                    damage = 18f;
                    moveSpeed = 3.5f;
                    break;
                case DinosaurType.Tyrannosaurus:
                    health = 320f;
                    damage = 42f;
                    moveSpeed = 4.4f;
                    detectionRadius = 36f;
                    break;
            }
        }

        private void FixedUpdate()
        {
            if (!IsServer)
            {
                return;
            }

            var target = FindNearestPlayer();
            if (target == null)
            {
                body.velocity = new Vector3(Mathf.Sin(Time.time * 0.35f), body.velocity.y, Mathf.Cos(Time.time * 0.29f));
                return;
            }

            var offset = target.transform.position - transform.position;
            var flat = new Vector3(offset.x, 0f, offset.z);
            var distance = flat.magnitude;

            if (distance > attackRange)
            {
                var velocity = flat.normalized * moveSpeed;
                body.velocity = new Vector3(velocity.x, body.velocity.y, velocity.z);
                transform.rotation = Quaternion.LookRotation(flat.normalized, Vector3.up);
            }
            else
            {
                body.velocity = new Vector3(0f, body.velocity.y, 0f);
                TryAttack(target);
            }
        }

        public void TakeDamage(float amount)
        {
            if (!IsServer)
            {
                return;
            }

            health -= amount;
            if (health <= 0f)
            {
                NetworkObject.Despawn();
            }
        }

        private SurvivalStats FindNearestPlayer()
        {
            SurvivalStats best = null;
            var bestDistance = detectionRadius;
            foreach (var stats in FindObjectsOfType<SurvivalStats>())
            {
                var distance = Vector3.Distance(transform.position, stats.transform.position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = stats;
                }
            }

            return best;
        }

        private void TryAttack(SurvivalStats target)
        {
            if (Time.time < nextAttackTime)
            {
                return;
            }

            nextAttackTime = Time.time + 1.5f;
            target.ApplyDamage(damage);
        }
    }
}
