using Microsoft.Extensions.Logging;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Application.Mappings;
using RestaurantsMicroServiceApiNet.Domain.Entities;
using RestaurantsMicroServiceApiNet.Domain.Interfaces;

namespace RestaurantsMicroServiceApiNet.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ILogger<CategoryService> _logger;

        public List<string> Errors { get; private set; } = new List<string>();

        public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            _logger.LogInformation("Getting all categories");
            var categories = await _categoryRepository.GetAll();
            return categories.Select(c => c.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<IEnumerable<CategoryDTO>> GetActive()
        {
            _logger.LogInformation("Getting active categories");
            var categories = await _categoryRepository.GetActive();
            return categories.Select(c => c.ToDTO()).Where(dto => dto != null)!;
        }

        public async Task<CategoryDTO?> GetById(int id)
        {
            _logger.LogInformation("Getting category by ID: {Id}", id);
            var category = await _categoryRepository.GetById(id);
            return category.ToDTO();
        }

        public async Task<CategoryDTO?> Add(CreateCategoryDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Creating new category: {Name}", dto.Name);
            var category = dto.ToEntity();
            await _categoryRepository.Add(category);
            await _categoryRepository.Save();
            return category.ToDTO();
        }

        public async Task<CategoryDTO?> Update(int id, UpdateCategoryDTO dto)
        {
            Errors.Clear();
            _logger.LogInformation("Updating category ID: {Id}", id);
            var existingCategory = await _categoryRepository.GetById(id);
            if (existingCategory == null)
            {
                Errors.Add("Category not found");
                return null;
            }
            dto.UpdateEntity(existingCategory);
            _categoryRepository.Update(existingCategory);
            await _categoryRepository.Save();
            return existingCategory.ToDTO();
        }

        public async Task<CategoryDTO?> Delete(int id)
        {
            _logger.LogInformation("Deactivating category ID: {Id}", id);
            var category = await _categoryRepository.GetById(id);
            if (category == null)
                return null;

            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            _categoryRepository.Update(category);
            await _categoryRepository.Save();

            return category.ToDTO();
        }
    }
}
