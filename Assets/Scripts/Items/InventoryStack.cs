using System;

namespace DinoSurvival.Items
{
    [Serializable]
    public struct InventoryStack
    {
        public string ItemId;
        public int Amount;

        public InventoryStack(string itemId, int amount)
        {
            ItemId = itemId;
            Amount = amount;
        }
    }
}
