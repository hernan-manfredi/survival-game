using System.Collections.Generic;
using DinoSurvival.Items;
using UnityEngine;

namespace DinoSurvival.Crafting
{
    [CreateAssetMenu(menuName = "Dino Survival/Crafting Recipe")]
    public sealed class CraftingRecipe : ScriptableObject
    {
        public string Id = "recipe_id";
        public string DisplayName = "Recipe";
        public Rarity MinimumStationRarity = Rarity.Common;
        public List<CraftingIngredient> Ingredients = new();
        public string ResultItemId = "item_id";
        public int ResultAmount = 1;
    }
}
