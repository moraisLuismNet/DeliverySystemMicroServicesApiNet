using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Domain.Entities;

namespace RestaurantsMicroServiceApiNet.Application.Mappings
{
    public static class MappingExtensions
    {
        public static RestaurantDTO? ToDTO(this Restaurant? restaurant)
        {
            if (restaurant == null) return null!;
            return new RestaurantDTO
            {
                Id = restaurant.Id,
                Name = restaurant.Name,
                Description = restaurant.Description,
                Address = restaurant.Address,
                Phone = restaurant.Phone,
                ImageUrl = restaurant.ImageUrl,
                IsActive = restaurant.IsActive
            };
        }

        public static Restaurant ToEntity(this CreateRestaurantDTO dto)
        {
            if (dto == null) return null!;
            return new Restaurant
            {
                Name = dto.Name,
                Description = dto.Description,
                Address = dto.Address,
                Phone = dto.Phone,
                ImageUrl = dto.ImageUrl
            };
        }

        public static void UpdateEntity(this UpdateRestaurantDTO dto, Restaurant entity)
        {
            if (dto == null || entity == null) return;
            if (dto.Name != null) entity.Name = dto.Name;
            if (dto.Description != null) entity.Description = dto.Description;
            if (dto.Address != null) entity.Address = dto.Address;
            if (dto.Phone != null) entity.Phone = dto.Phone;
            if (dto.ImageUrl != null) entity.ImageUrl = dto.ImageUrl;
            if (dto.IsActive.HasValue) entity.IsActive = dto.IsActive.Value;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        public static CategoryDTO? ToDTO(this Category? category)
        {
            if (category == null) return null!;
            return new CategoryDTO
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }

        public static Category ToEntity(this CreateCategoryDTO dto)
        {
            if (dto == null) return null!;
            return new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };
        }

        public static void UpdateEntity(this UpdateCategoryDTO dto, Category entity)
        {
            if (dto == null || entity == null) return;
            entity.Name = dto.Name;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.UpdatedAt = DateTime.UtcNow;
        }

        public static MenuItemDTO? ToDTO(this MenuItem? menuItem)
        {
            if (menuItem == null) return null!;
            return new MenuItemDTO
            {
                Id = menuItem.Id,
                RestaurantId = menuItem.RestaurantId,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Category = menuItem.Category,
                IsAvailable = menuItem.IsAvailable,
                ImageUrl = menuItem.ImageUrl,
                Stock = menuItem.Stock,
                CreatedAt = menuItem.CreatedAt
            };
        }

        public static MenuItem ToEntity(this CreateMenuItemDTO dto)
        {
            if (dto == null) return null!;
            return new MenuItem
            {
                RestaurantId = dto.RestaurantId,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Category = dto.Category,
                ImageUrl = dto.ImageUrl,
                Stock = dto.Stock
            };
        }

        public static void UpdateEntity(this UpdateMenuItemDTO dto, MenuItem entity)
        {
            if (dto == null || entity == null) return;
            if (dto.Name != null) entity.Name = dto.Name;
            if (dto.Description != null) entity.Description = dto.Description;
            if (dto.Price.HasValue) entity.Price = dto.Price.Value;
            if (dto.Category != null) entity.Category = dto.Category;
            if (dto.IsAvailable.HasValue) entity.IsAvailable = dto.IsAvailable.Value;
            if (dto.ImageUrl != null) entity.ImageUrl = dto.ImageUrl;
            if (dto.Stock.HasValue) entity.Stock = dto.Stock.Value;
            entity.UpdatedAt = DateTime.UtcNow;
        }
    }
}
