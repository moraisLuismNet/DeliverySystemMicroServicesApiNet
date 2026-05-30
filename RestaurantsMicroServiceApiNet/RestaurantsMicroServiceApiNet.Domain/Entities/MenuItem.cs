using RestaurantsMicroServiceApiNet.Domain.Common;

namespace RestaurantsMicroServiceApiNet.Domain.Entities
{
    public class MenuItem : BaseEntity
    {
        public int RestaurantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
        public string? ImageUrl { get; set; }
        public int Stock { get; set; }
    }
}
