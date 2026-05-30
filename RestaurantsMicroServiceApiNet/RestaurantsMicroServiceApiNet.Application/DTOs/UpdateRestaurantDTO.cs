namespace RestaurantsMicroServiceApiNet.Application.DTOs
{
    public class UpdateRestaurantDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsActive { get; set; }
    }
}
