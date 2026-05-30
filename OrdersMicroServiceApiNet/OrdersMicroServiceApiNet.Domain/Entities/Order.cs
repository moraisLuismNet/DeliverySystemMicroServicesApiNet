namespace OrdersMicroServiceApiNet.Domain.Entities
{
    public class Order : Common.BaseEntity
    {
        public string UserId { get; set; } = null!;
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
        public string DeliveryAddress { get; set; } = null!;
        public string? Reference { get; set; }
        public string? Origin { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
