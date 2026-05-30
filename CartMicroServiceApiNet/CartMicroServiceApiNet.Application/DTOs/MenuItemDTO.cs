namespace CartMicroServiceApiNet.Application.DTOs
{
    public class MenuItemDTO
    {
        public int Id { get; set; }
        public int RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? Category { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImageUrl { get; set; }
        public int Stock { get; set; }
    }
}
