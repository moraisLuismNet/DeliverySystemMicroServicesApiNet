using System.ComponentModel.DataAnnotations;

namespace RestaurantsMicroServiceApiNet.Application.DTOs
{
    public class CreateCategoryDTO
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
