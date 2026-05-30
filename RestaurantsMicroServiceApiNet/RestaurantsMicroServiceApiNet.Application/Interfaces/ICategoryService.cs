using RestaurantsMicroServiceApiNet.Application.DTOs;

namespace RestaurantsMicroServiceApiNet.Application.Interfaces
{
    public interface ICategoryService
    {
        List<string> Errors { get; }
        Task<IEnumerable<CategoryDTO>> GetAll();
        Task<IEnumerable<CategoryDTO>> GetActive();
        Task<CategoryDTO?> GetById(int id);
        Task<CategoryDTO?> Add(CreateCategoryDTO dto);
        Task<CategoryDTO?> Update(int id, UpdateCategoryDTO dto);
        Task<CategoryDTO?> Delete(int id);
    }
}
