using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantsMicroServiceApiNet.Application.DTOs;
using RestaurantsMicroServiceApiNet.Application.Interfaces;
using RestaurantsMicroServiceApiNet.Helpers;

namespace RestaurantsMicroServiceApiNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : BaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService, ResponseHelper responseHelper)
            : base(responseHelper)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> GetAll()
        {
            return await ExecuteAsync(async () => (IEnumerable<CategoryDTO>?)await _categoryService.GetAll(), "Categories retrieved successfully");
        }

        [HttpGet("active")]
        public async Task<ActionResult<ApiResponse<IEnumerable<CategoryDTO>>>> GetActive()
        {
            return await ExecuteAsync(async () => (IEnumerable<CategoryDTO>?)await _categoryService.GetActive(), "Active categories retrieved successfully");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> GetById(int id)
        {
            return await ExecuteAsync(async () => (CategoryDTO?)await _categoryService.GetById(id), "Category retrieved successfully");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> Create([FromBody] CreateCategoryDTO dto)
        {
            return await ExecuteAsync(async () => (CategoryDTO?)await _categoryService.Add(dto), "Category created successfully");
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> Update(int id, [FromBody] UpdateCategoryDTO dto)
        {
            return await ExecuteAsync(async () => (CategoryDTO?)await _categoryService.Update(id, dto), "Category updated successfully");
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDTO>>> Delete(int id)
        {
            return await ExecuteAsync(async () => (CategoryDTO?)await _categoryService.Delete(id), "Category deactivated successfully");
        }
    }
}
