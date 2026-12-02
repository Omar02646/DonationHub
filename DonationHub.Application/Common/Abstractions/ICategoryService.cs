
using DonationHub.Application.Features.Categories;
using DonationHub.Application.Features.Categories.Create;
using DonationHub.Application.Features.Categories.Delete;
using DonationHub.Application.Features.Categories.Update;

namespace DonationHub.Application.Common.Abstractions
{
    public interface ICategoryService
    {
        Task<CreateCategoryOutcome> CreateAsync(
            CreateCategoryRequest request);



        Task<IReadOnlyList<CategoryResponse>> GetAllAsync();


        Task<CategoryResponse?> GetByIdAsync(Guid id);


        Task<UpdateCategoryOutcome> UpdateAsync(
            Guid id,
            UpdateCategoryRequest request);


        Task<DeleteCategoryOutcome> DeleteAsync(Guid id);
    }
}
