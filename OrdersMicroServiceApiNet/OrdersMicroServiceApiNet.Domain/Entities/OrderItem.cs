namespace OrdersMicroServiceApiNet.Domain.Entities
{
    public class OrderItem : Common.BaseEntity
    {
        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Order Order { get; set; } = null!;
    }
}
