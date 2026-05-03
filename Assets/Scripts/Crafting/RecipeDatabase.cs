using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DinoSurvival.Crafting
{
    public sealed class RecipeDatabase : MonoBehaviour
    {
        public static RecipeDatabase Instance { get; private set; }

        [SerializeField] private List<CraftingRecipe> recipes = new();
        private readonly Dictionary<string, CraftingRecipe> byId = new();

        public IReadOnlyList<CraftingRecipe> Recipes => recipes;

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

        public void SetRuntimeRecipes(IEnumerable<CraftingRecipe> runtimeRecipes)
        {
            recipes = runtimeRecipes.ToList();
            RebuildIndex();
        }

        public CraftingRecipe Get(string id)
        {
            byId.TryGetValue(id, out var recipe);
            return recipe;
        }

        private void RebuildIndex()
        {
            byId.Clear();
            foreach (var recipe in recipes.Where(recipe => recipe != null && !string.IsNullOrWhiteSpace(recipe.Id)))
            {
                byId[recipe.Id] = recipe;
            }
        }
    }
}
