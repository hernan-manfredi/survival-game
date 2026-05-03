using UnityEngine;

namespace DinoSurvival.Items
{
    [CreateAssetMenu(menuName = "Dino Survival/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        public string Id = "item_id";
        public string DisplayName = "Item";
        public ItemCategory Category = ItemCategory.Material;
        public Rarity Rarity = Rarity.Common;
        public int MaxStack = 50;
        public float Damage = 0f;
        public float HarvestPower = 1f;
        public float Nutrition = 0f;
    }
}
