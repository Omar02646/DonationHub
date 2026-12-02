
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Categories;
using DonationHub.Application.Features.Categories.Create;
using DonationHub.Application.Features.Categories.Delete;
using DonationHub.Application.Features.Categories.Update;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ClientModel.Primitives;
using System.Data.Common;

namespace DonationHub.Infrastructure.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _dbContext;

        private readonly IGenericRepository<Category, Guid>
            _categoryRepository;

        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(
            AppDbContext dbContext,
            IGenericRepository<Category, Guid> categoryRepository,
            IUnitOfWork unitOfWork)
        {
            _dbContext = dbContext;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateCategoryOutcome> CreateAsync(
            CreateCategoryRequest request)
        {
            // Step 1: Check duplicate names

            var nameAr = request.NameAr.Trim();
            var nameEn = request.NameEn.Trim();
           
            var nameAlreadyExists = await _dbContext
                .Set<Category>()
                .AnyAsync(c =>
                    c.NameAr == nameAr ||
                    c.NameEn == nameEn);

            if (nameAlreadyExists)
            {
                return new CreateCategoryOutcome(
                    false,
                    "Category.NameAlreadyExists");
            }


            // Step 2: Create Category entity

            var category = new Category(
                nameAr,
                nameEn,
                request.DescriptionAr,
                request.DescriptionEn,
                DateTime.UtcNow
            );


            try
            {
                await _categoryRepository.AddAsync(category);

                await _unitOfWork.CompleteAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                     (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return new CreateCategoryOutcome(
                    false,
                    "Category.NameAlreadyExists");
            }

            return new CreateCategoryOutcome(
                true,
                CategoryId: category.Id);




            
        }



        public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync()
        {
            return await _dbContext.Set<Category>()
                .AsNoTracking()
                .Select(c => new CategoryResponse(
                    c.Id,
                    c.NameAr,
                    c.NameEn,
                    c.DescriptionAr,
                    c.DescriptionEn))
                .ToListAsync();
        }




        public async Task<CategoryResponse?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Category>()
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryResponse(
                    c.Id,
                    c.NameAr,
                    c.NameEn,
                    c.DescriptionAr,
                    c.DescriptionEn))
                .FirstOrDefaultAsync();
        }







        public async Task<UpdateCategoryOutcome> UpdateAsync(
            Guid id,
            UpdateCategoryRequest request)
        {
            // 1. Get the existing Category
            var categoryToUpdate = await _categoryRepository.GetByIdAsync(id);

            // 2. Check if Category exists
            if (categoryToUpdate is null)
            {
                return new UpdateCategoryOutcome(
                    false,
                    "Category.NotFound");
            }

            // 3. Normalize names
            var nameAr = request.NameAr.Trim();
            var nameEn = request.NameEn.Trim();

            // 4. Check duplicate names (excluding current Category)
            var categoryAlreadyExists = await _dbContext.Set<Category>()
                .AnyAsync(c =>
                    c.Id != id &&
                    (c.NameAr == nameAr || c.NameEn == nameEn));

            if (categoryAlreadyExists)
            {
                return new UpdateCategoryOutcome(
                    false,
                    "Category.NameAlreadyExists");
            }

            // 5. Update and save Category
            try
            {
                categoryToUpdate.UpdateDetails(
                    nameAr,
                    nameEn,
                    request.DescriptionAr,
                    request.DescriptionEn,
                    DateTime.UtcNow);

                await _unitOfWork.CompleteAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 || sqlEx.Number == 2627))
            {
                return new UpdateCategoryOutcome(
                    false,
                    "Category.NameAlreadyExists");
            }

            // 6. Return success
            return new UpdateCategoryOutcome(true);
        }



        public async Task<DeleteCategoryOutcome> DeleteAsync(Guid id)
        {
           

          var category =   await _dbContext.Set<Category>()
                .FirstOrDefaultAsync(c=>c.Id==id);

           
            if (category is null)
            {

                return new DeleteCategoryOutcome(
                    false,
                    "Category.NotFound"

                    );
            }

     

            var categoryHasCampaigns = await _dbContext.Set<Campaign>()
                .IgnoreQueryFilters()
                .AnyAsync(c => c.CategoryId == category.Id);


            try
            {
                category.EnsureCanBeDeleted(categoryHasCampaigns);
            }
            catch (InvalidOperationException)
            {
                return new DeleteCategoryOutcome(
                    false,
                    "Category.HasCampaigns");
            }








            try
            {
                _categoryRepository.Remove(category);

                await _unitOfWork.CompleteAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      sqlEx.Number == 547)
            {
                return new DeleteCategoryOutcome(
                    false,
                    "Category.HasCampaigns");
            }

            return new DeleteCategoryOutcome(true);


          

           
        }



    }
}
