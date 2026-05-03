using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Items
{
    public sealed class Inventory : NetworkBehaviour
    {
        [SerializeField] private int slots = 24;
        [SerializeField] private List<InventoryStack> stacks = new();

        public IReadOnlyList<InventoryStack> Stacks => stacks;

        public bool Has(string itemId, int amount)
        {
            return stacks.Where(stack => stack.ItemId == itemId).Sum(stack => stack.Amount) >= amount;
        }

        public bool TryAdd(string itemId, int amount)
        {
            if (amount <= 0 || string.IsNullOrWhiteSpace(itemId))
            {
                return false;
            }

            var definition = ItemDatabase.Instance != null ? ItemDatabase.Instance.Get(itemId) : null;
            var maxStack = definition != null ? Mathf.Max(1, definition.MaxStack) : 50;

            for (var i = 0; i < stacks.Count && amount > 0; i++)
            {
                if (stacks[i].ItemId != itemId || stacks[i].Amount >= maxStack)
                {
                    continue;
                }

                var add = Mathf.Min(amount, maxStack - stacks[i].Amount);
                stacks[i] = new InventoryStack(itemId, stacks[i].Amount + add);
                amount -= add;
            }

            while (amount > 0 && stacks.Count < slots)
            {
                var add = Mathf.Min(amount, maxStack);
                stacks.Add(new InventoryStack(itemId, add));
                amount -= add;
            }

            return amount == 0;
        }

        public bool TryRemove(string itemId, int amount)
        {
            if (!Has(itemId, amount))
            {
                return false;
            }

            for (var i = stacks.Count - 1; i >= 0 && amount > 0; i--)
            {
                if (stacks[i].ItemId != itemId)
                {
                    continue;
                }

                var remove = Mathf.Min(amount, stacks[i].Amount);
                var remaining = stacks[i].Amount - remove;
                amount -= remove;

                if (remaining <= 0)
                {
                    stacks.RemoveAt(i);
                }
                else
                {
                    stacks[i] = new InventoryStack(itemId, remaining);
                }
            }

            return true;
        }

        [ServerRpc(RequireOwnership = false)]
        public void AddItemServerRpc(string itemId, int amount)
        {
            TryAdd(itemId, amount);
        }
    }
}
