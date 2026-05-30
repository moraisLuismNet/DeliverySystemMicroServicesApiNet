namespace RestaurantsMicroServiceApiNet.Application.DTOs
{
    public class UpdateMenuItemDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Category { get; set; }
        public bool? IsAvailable { get; set; }
        public string? ImageUrl { get; set; }
        public int? Stock { get; set; }
    }
}
