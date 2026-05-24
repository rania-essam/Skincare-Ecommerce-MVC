using Ecommerce.BLL.Dtos;
using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using Ecommerce.DAL.Repositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class CateogryService : ICateogryService
    {
        private readonly ICateogryRepo _cateogryRepo;

        public CateogryService(ICateogryRepo cateogryRepo)
        {
            _cateogryRepo= cateogryRepo;
        }
        public async Task AddAsync(AddCategoryDto _category)
        {
            Cateogry cateogry = new Cateogry
            {
                Name= _category.Name,
                Description= _category.Description,
                ImageUrl= _category.ImageUrl,
                CreatedAt= _category.CreatedAt

            };

           await  _cateogryRepo.AddAsync(cateogry);
        }


        public async Task DeleteAsync(int id)
        {

            await _cateogryRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<GetCategoryDto>> GetAllAsync()
        {
            var categories = await _cateogryRepo.GetAllAsync();

                var categoryDtos = categories.Select(c => new GetCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt
                });

            return categoryDtos;
        }

        public async Task<GetCategoryDto?> GetByIdAsync(int id)
        {
            var category = await _cateogryRepo.GetAsync(id);
            if(category == null)
                throw new Exception("Category not found");

            GetCategoryDto categoryDto = new GetCategoryDto();

            categoryDto.Id = category.Id;
            categoryDto.Name = category.Name;
            categoryDto.Description = category.Description;
            categoryDto.CreatedAt = category.CreatedAt;

            return categoryDto;


        }

        public async Task UpdateAsync(UpdateCategoryDto category)
        {
            var existingCategory = await _cateogryRepo.GetAsync(category.ID);
            if (existingCategory == null)
                throw new Exception("Category not found");

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            existingCategory.ImageUrl = category.ImageUrl;
            existingCategory.CreatedAt = category.CreatedAt;


            await _cateogryRepo.UpdateAsync(existingCategory);

        }
    }
}
