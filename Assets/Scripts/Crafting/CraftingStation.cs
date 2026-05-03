using System.Collections.Generic;
using System.Linq;
using DinoSurvival.Items;
using Unity.Netcode;
using UnityEngine;

namespace DinoSurvival.Crafting
{
    public sealed class CraftingStation : NetworkBehaviour
    {
        [SerializeField] private Rarity stationRarity = Rarity.Common;
        [SerializeField] private List<CraftingRecipe> recipes = new();

        public void SetRuntimeRecipes(IEnumerable<CraftingRecipe> runtimeRecipes)
        {
            recipes = runtimeRecipes.ToList();
        }

        public bool TryCraft(Inventory inventory, CraftingRecipe recipe)
        {
            if (inventory == null || recipe == null || recipe.MinimumStationRarity > stationRarity)
            {
                return false;
            }

            if (recipe.Ingredients.Any(ingredient => !inventory.Has(ingredient.ItemId, ingredient.Amount)))
            {
                return false;
            }

            foreach (var ingredient in recipe.Ingredients)
            {
                inventory.TryRemove(ingredient.ItemId, ingredient.Amount);
            }

            return inventory.TryAdd(recipe.ResultItemId, recipe.ResultAmount);
        }
    }
}
