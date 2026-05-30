namespace CartMicroServiceApiNet.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;
        public int MenuItemId { get; set; }
        public string? MenuItemName { get; set; }
        public string? ImageUrl { get; set; }
        public int Stock { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
