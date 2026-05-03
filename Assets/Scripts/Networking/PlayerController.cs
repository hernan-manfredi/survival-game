using DinoSurvival.AI;
using DinoSurvival.Core;
using DinoSurvival.Items;
using DinoSurvival.Survival;
using DinoSurvival.World;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Networking
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Inventory))]
    [RequireComponent(typeof(SurvivalStats))]
    [RequireComponent(typeof(FactionMember))]
    public sealed class PlayerController : NetworkBehaviour
    {
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float lookSensitivity = 2f;
        [SerializeField] private float interactRange = 4f;

        private CharacterController controller;
        private Inventory inventory;
        private SurvivalStats stats;
        private Camera playerCamera;
        private float pitch;
        private Vector3 verticalVelocity;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            inventory = GetComponent<Inventory>();
            stats = GetComponent<SurvivalStats>();
        }

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
            {
                return;
            }

            playerCamera = new GameObject("Player Camera").AddComponent<Camera>();
            playerCamera.transform.SetParent(transform);
            playerCamera.transform.localPosition = new Vector3(0f, 1.55f, 0.15f);
            playerCamera.nearClipPlane = 0.03f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (!IsOwner)
            {
                return;
            }

            Look();
            Move();

            if (Input.GetMouseButtonDown(0))
            {
                UsePrimary();
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                UsePrimary();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        private void Look()
        {
            var mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
            var mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
            transform.Rotate(Vector3.up * mouseX);
            pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Move()
        {
            var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);
            var speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            var worldMove = transform.TransformDirection(input) * speed;

            if (controller.isGrounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -1f;
            }

            verticalVelocity.y += Physics.gravity.y * Time.deltaTime;
            controller.Move((worldMove + verticalVelocity) * Time.deltaTime);
        }

        private void UsePrimary()
        {
            if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out var hit, interactRange))
            {
                return;
            }

            var networkObject = hit.collider.GetComponentInParent<NetworkObject>();
            if (networkObject != null)
            {
                InteractServerRpc(networkObject.NetworkObjectId);
            }
        }

        [ServerRpc]
        private void InteractServerRpc(ulong targetId)
        {
            if (!NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var target))
            {
                return;
            }

            var toolPower = CurrentToolPower();
            if (target.TryGetComponent<HarvestableResource>(out var resource))
            {
                var amount = resource.Harvest(toolPower);
                inventory.TryAdd(resource.ItemId, amount);
                return;
            }

            var damage = 10f * toolPower;
            if (target.TryGetComponent<DinosaurAI>(out var dinosaur))
            {
                dinosaur.TakeDamage(damage);
                return;
            }

            if (target.TryGetComponent<SurvivalStats>(out var enemyStats) &&
                target.TryGetComponent<FactionMember>(out var targetFaction) &&
                TryGetComponent<FactionMember>(out var ownFaction) &&
                ownFaction.IsEnemy(targetFaction))
            {
                enemyStats.ApplyDamage(damage);
            }
        }

        private float CurrentToolPower()
        {
            var best = 1f;
            foreach (var stack in inventory.Stacks)
            {
                var item = ItemDatabase.Instance.Get(stack.ItemId);
                if (item == null || (item.Category != ItemCategory.Tool && item.Category != ItemCategory.Weapon))
                {
                    continue;
                }

                best = Mathf.Max(best, Mathf.Max(item.HarvestPower, item.Damage / 10f) * item.Rarity.PowerMultiplier());
            }

            return best;
        }
    }
}
