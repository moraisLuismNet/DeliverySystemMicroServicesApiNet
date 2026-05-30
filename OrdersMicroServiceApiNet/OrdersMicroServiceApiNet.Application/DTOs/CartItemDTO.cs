namespace OrdersMicroServiceApiNet.Application.DTOs
{
    public class CartItemDTO
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
