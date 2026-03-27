namespace CharlieDobson_StackableItems_Programming2
{
    internal abstract class Item
    {
        public string description;
        public bool IsStackable;
        public int Value;

        public Item(string writtenDescription, bool IsItStackable, int MoneyValue)
        {
            description = writtenDescription;
            IsStackable = IsItStackable;
            Value = MoneyValue;
        }
    }
}
