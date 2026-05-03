using DinoSurvival.Items;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Crafting
{
    [RequireComponent(typeof(Inventory))]
    public sealed class PlayerCrafting : NetworkBehaviour
    {
        private Inventory inventory;

        private void Awake()
        {
            inventory = GetComponent<Inventory>();
        }

        public void RequestCraft(string recipeId)
        {
            if (IsOwner)
            {
                CraftServerRpc(recipeId);
            }
        }

        [ServerRpc]
        private void CraftServerRpc(string recipeId)
        {
            var recipe = RecipeDatabase.Instance != null ? RecipeDatabase.Instance.Get(recipeId) : null;
            if (recipe == null)
            {
                return;
            }

            foreach (var ingredient in recipe.Ingredients)
            {
                if (!inventory.Has(ingredient.ItemId, ingredient.Amount))
                {
                    return;
                }
            }

            foreach (var ingredient in recipe.Ingredients)
            {
                inventory.TryRemove(ingredient.ItemId, ingredient.Amount);
            }

            inventory.TryAdd(recipe.ResultItemId, recipe.ResultAmount);
        }
    }
}
