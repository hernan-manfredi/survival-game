using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DinoSurvival.Items
{
    public sealed class ItemDatabase : MonoBehaviour
    {
        public static ItemDatabase Instance { get; private set; }

        [SerializeField] private List<ItemDefinition> items = new();
        private readonly Dictionary<string, ItemDefinition> byId = new();

        public IReadOnlyList<ItemDefinition> Items => items;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            RebuildIndex();
        }

        public void SetRuntimeItems(IEnumerable<ItemDefinition> definitions)
        {
            items = definitions.ToList();
            RebuildIndex();
        }

        public ItemDefinition Get(string id)
        {
            byId.TryGetValue(id, out var item);
            return item;
        }

        private void RebuildIndex()
        {
            byId.Clear();
            foreach (var item in items.Where(item => item != null && !string.IsNullOrWhiteSpace(item.Id)))
            {
                byId[item.Id] = item;
            }
        }
    }
}
