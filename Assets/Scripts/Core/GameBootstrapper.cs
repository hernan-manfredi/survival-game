using System.Collections.Generic;
using System.Reflection;
using DinoSurvival.AI;
using DinoSurvival.Crafting;
using DinoSurvival.Items;
using DinoSurvival.Networking;
using DinoSurvival.Survival;
using DinoSurvival.UI;
using DinoSurvival.World;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

namespace DinoSurvival.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        private GameObject playerPrefab;
        private GameObject resourcePrefab;
        private GameObject dinosaurPrefab;
        private bool worldSpawned;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (FindObjectOfType<GameBootstrapper>() != null)
            {
                return;
            }

            var boot = new GameObject("Game Bootstrapper");
            boot.AddComponent<GameBootstrapper>();
            DontDestroyOnLoad(boot);
        }

        private void Awake()
        {
            EnsureCoreServices();
            EnsureEnvironment();
            BuildNetworkPrefabs();
        }

        private void Start()
        {
            NetworkManager.Singleton.OnServerStarted += SpawnWorldOnce;
        }

        private void EnsureCoreServices()
        {
            if (FindObjectOfType<FactionManager>() == null)
            {
                new GameObject("Faction Manager").AddComponent<FactionManager>();
            }

            if (FindObjectOfType<ItemDatabase>() == null)
            {
                var database = new GameObject("Item Database").AddComponent<ItemDatabase>();
                database.SetRuntimeItems(CreateRuntimeItems());
            }

            if (FindObjectOfType<RecipeDatabase>() == null)
            {
                var recipes = new GameObject("Recipe Database").AddComponent<RecipeDatabase>();
                recipes.SetRuntimeRecipes(CreateRuntimeRecipes());
            }

            if (NetworkManager.Singleton == null)
            {
                var networkObject = new GameObject("Network Manager");
                var manager = networkObject.AddComponent<NetworkManager>();
                var transport = networkObject.AddComponent<UnityTransport>();
                manager.NetworkConfig.NetworkTransport = transport;
                manager.NetworkConfig.TickRate = 30;
                manager.NetworkConfig.ConnectionApproval = false;
                manager.NetworkConfig.EnableSceneManagement = false;
                DontDestroyOnLoad(networkObject);
            }

            if (FindObjectOfType<MultiplayerMenu>() == null)
            {
                new GameObject("Multiplayer Menu").AddComponent<MultiplayerMenu>();
            }

            if (FindObjectOfType<SurvivalHud>() == null)
            {
                new GameObject("Survival HUD").AddComponent<SurvivalHud>();
            }

            if (FindObjectOfType<CraftingHud>() == null)
            {
                new GameObject("Crafting HUD").AddComponent<CraftingHud>();
            }
        }

        private void EnsureEnvironment()
        {
            if (FindObjectOfType<Light>() == null)
            {
                var light = new GameObject("Sun").AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1.2f;
                light.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            }

            if (Camera.main == null)
            {
                var camera = new GameObject("Overview Camera").AddComponent<Camera>();
                camera.transform.position = new Vector3(0f, 24f, -28f);
                camera.transform.rotation = Quaternion.Euler(55f, 0f, 0f);
            }

            if (GameObject.Find("Arena Ground") == null)
            {
                var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
                ground.name = "Arena Ground";
                ground.transform.position = new Vector3(0f, -0.55f, 0f);
                ground.transform.localScale = new Vector3(80f, 1f, 80f);
                ground.GetComponent<Renderer>().material.color = new Color(0.22f, 0.38f, 0.24f);
            }
        }

        private void BuildNetworkPrefabs()
        {
            playerPrefab = CreatePlayerPrefab();
            resourcePrefab = CreateResourcePrefab();
            dinosaurPrefab = CreateDinosaurPrefab();

            var manager = NetworkManager.Singleton;
            manager.NetworkConfig.PlayerPrefab = playerPrefab;
            manager.AddNetworkPrefab(resourcePrefab);
            manager.AddNetworkPrefab(dinosaurPrefab);
        }

        private GameObject CreatePlayerPrefab()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Network Player Prefab";
            Destroy(player.GetComponent<CapsuleCollider>());
            player.SetActive(false);
            DontDestroyOnLoad(player);

            AssignNetworkObjectHash(player.AddComponent<NetworkObject>(), 1001);
            var controller = player.AddComponent<CharacterController>();
            controller.center = new Vector3(0f, 1f, 0f);
            controller.height = 2f;
            controller.radius = 0.4f;
            var inventory = player.AddComponent<Inventory>();
            inventory.TryAdd("stone_axe", 1);
            player.AddComponent<SurvivalStats>();
            player.AddComponent<FactionMember>();
            player.AddComponent<PlayerCrafting>();
            player.AddComponent<PlayerController>();
            player.GetComponent<Renderer>().material.color = new Color(0.18f, 0.4f, 0.86f);
            return player;
        }

        private GameObject CreateResourcePrefab()
        {
            var resource = GameObject.CreatePrimitive(PrimitiveType.Cube);
            resource.name = "Resource Node Prefab";
            resource.SetActive(false);
            DontDestroyOnLoad(resource);
            AssignNetworkObjectHash(resource.AddComponent<NetworkObject>(), 1002);
            resource.AddComponent<HarvestableResource>();
            return resource;
        }

        private GameObject CreateDinosaurPrefab()
        {
            var dinosaur = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dinosaur.name = "Dinosaur Prefab";
            dinosaur.SetActive(false);
            DontDestroyOnLoad(dinosaur);
            dinosaur.transform.localScale = new Vector3(1.8f, 1.8f, 3.2f);
            AssignNetworkObjectHash(dinosaur.AddComponent<NetworkObject>(), 1003);
            dinosaur.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            dinosaur.AddComponent<DinosaurAI>();
            dinosaur.GetComponent<Renderer>().material.color = new Color(0.43f, 0.48f, 0.26f);
            return dinosaur;
        }

        private void SpawnWorldOnce()
        {
            if (worldSpawned)
            {
                return;
            }

            worldSpawned = true;
            SpawnResources();
            SpawnDinosaurs();
        }

        private void SpawnResources()
        {
            var resourceTypes = new[]
            {
                ("wood", Rarity.Common, 3, new Color(0.42f, 0.27f, 0.13f)),
                ("stone", Rarity.Common, 3, new Color(0.45f, 0.46f, 0.44f)),
                ("iron_ore", Rarity.Rare, 2, Rarity.Rare.Color()),
                ("obsidian", Rarity.Epic, 1, Rarity.Epic.Color()),
                ("rex_core", Rarity.Legendary, 1, Rarity.Legendary.Color()),
                ("sunshard", Rarity.Divine, 1, Rarity.Divine.Color())
            };

            for (var i = 0; i < 36; i++)
            {
                var data = resourceTypes[Random.Range(0, resourceTypes.Length)];
                var node = Instantiate(resourcePrefab);
                node.SetActive(true);
                node.transform.position = RandomPoint(34f);
                node.transform.localScale = Vector3.one * Random.Range(0.8f, 1.8f);
                node.GetComponent<Renderer>().material.color = data.Item4;
                node.GetComponent<HarvestableResource>().Configure(data.Item1, data.Item2, data.Item3);
                node.GetComponent<NetworkObject>().Spawn();
            }
        }

        private void SpawnDinosaurs()
        {
            for (var i = 0; i < 14; i++)
            {
                var dino = Instantiate(dinosaurPrefab);
                dino.SetActive(true);
                dino.transform.position = RandomPoint(32f) + Vector3.up;
                var type = (DinosaurType)Random.Range(0, 4);
                dino.GetComponent<DinosaurAI>().Configure(type);
                dino.name = $"{type}";
                dino.GetComponent<NetworkObject>().Spawn();
            }
        }

        private static Vector3 RandomPoint(float radius)
        {
            return new Vector3(Random.Range(-radius, radius), 0.5f, Random.Range(-radius, radius));
        }

        private static IReadOnlyList<ItemDefinition> CreateRuntimeItems()
        {
            return new[]
            {
                Item("wood", "Wood", ItemCategory.Material, Rarity.Common, 80),
                Item("stone", "Stone", ItemCategory.Material, Rarity.Common, 80),
                Item("hide", "Hide", ItemCategory.Material, Rarity.Common, 50),
                Item("iron_ore", "Iron Ore", ItemCategory.Material, Rarity.Rare, 50),
                Item("obsidian", "Obsidian", ItemCategory.Material, Rarity.Epic, 30),
                Item("rex_core", "Rex Core", ItemCategory.Material, Rarity.Legendary, 10),
                Item("sunshard", "Sunshard", ItemCategory.Material, Rarity.Divine, 5),
                Item("stone_axe", "Stone Axe", ItemCategory.Tool, Rarity.Common, 1, harvestPower: 2f, damage: 8f),
                Item("iron_spear", "Iron Spear", ItemCategory.Weapon, Rarity.Rare, 1, harvestPower: 1.5f, damage: 18f),
                Item("obsidian_blade", "Obsidian Blade", ItemCategory.Weapon, Rarity.Epic, 1, harvestPower: 2.2f, damage: 30f),
                Item("rexbreaker", "Rexbreaker", ItemCategory.Weapon, Rarity.Legendary, 1, harvestPower: 3f, damage: 46f),
                Item("divine_sun_hammer", "Divine Sun Hammer", ItemCategory.Weapon, Rarity.Divine, 1, harvestPower: 4f, damage: 80f),
                Item("cooked_meat", "Cooked Meat", ItemCategory.Food, Rarity.Common, 20, nutrition: 35f)
            };
        }

        private static IReadOnlyList<CraftingRecipe> CreateRuntimeRecipes()
        {
            return new[]
            {
                Recipe("stone_axe", "Stone Axe", "stone_axe", 1, ("wood", 3), ("stone", 4)),
                Recipe("iron_spear", "Iron Spear", "iron_spear", 1, ("wood", 4), ("iron_ore", 5)),
                Recipe("obsidian_blade", "Obsidian Blade", "obsidian_blade", 1, ("obsidian", 5), ("iron_ore", 4)),
                Recipe("rexbreaker", "Rexbreaker", "rexbreaker", 1, ("obsidian", 8), ("rex_core", 2)),
                Recipe("divine_sun_hammer", "Divine Sun Hammer", "divine_sun_hammer", 1, ("sunshard", 3), ("rex_core", 3), ("obsidian", 12))
            };
        }

        private static ItemDefinition Item(
            string id,
            string displayName,
            ItemCategory category,
            Rarity rarity,
            int maxStack,
            float harvestPower = 1f,
            float damage = 0f,
            float nutrition = 0f)
        {
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.Id = id;
            item.DisplayName = displayName;
            item.Category = category;
            item.Rarity = rarity;
            item.MaxStack = maxStack;
            item.HarvestPower = harvestPower;
            item.Damage = damage;
            item.Nutrition = nutrition;
            return item;
        }

        private static void AssignNetworkObjectHash(NetworkObject networkObject, uint hash)
        {
            var type = typeof(NetworkObject);
            var field = type.GetField("GlobalObjectIdHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(networkObject, hash);
                return;
            }

            var property = type.GetProperty("GlobalObjectIdHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (property != null && property.CanWrite)
            {
                property.SetValue(networkObject, hash);
            }
        }

        private static CraftingRecipe Recipe(string id, string displayName, string resultItemId, int resultAmount, params (string id, int amount)[] ingredients)
        {
            var recipe = ScriptableObject.CreateInstance<CraftingRecipe>();
            recipe.Id = id;
            recipe.DisplayName = displayName;
            recipe.ResultItemId = resultItemId;
            recipe.ResultAmount = resultAmount;
            foreach (var ingredient in ingredients)
            {
                recipe.Ingredients.Add(new CraftingIngredient { ItemId = ingredient.id, Amount = ingredient.amount });
            }

            return recipe;
        }
    }
}
