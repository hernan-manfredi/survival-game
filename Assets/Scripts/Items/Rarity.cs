using UnityEngine;

namespace DinoSurvival.Items
{
    public enum Rarity
    {
        Common,
        Rare,
        Epic,
        Legendary,
        Divine
    }

    public static class RarityExtensions
    {
        public static Color Color(this Rarity rarity)
        {
            return rarity switch
            {
                Rarity.Common => new Color(0.75f, 0.78f, 0.72f),
                Rarity.Rare => new Color(0.24f, 0.58f, 1f),
                Rarity.Epic => new Color(0.68f, 0.32f, 1f),
                Rarity.Legendary => new Color(1f, 0.58f, 0.14f),
                Rarity.Divine => new Color(1f, 0.96f, 0.48f),
                _ => Color.white
            };
        }

        public static float PowerMultiplier(this Rarity rarity)
        {
            return rarity switch
            {
                Rarity.Common => 1f,
                Rarity.Rare => 1.35f,
                Rarity.Epic => 1.85f,
                Rarity.Legendary => 2.6f,
                Rarity.Divine => 4f,
                _ => 1f
            };
        }
    }
}
