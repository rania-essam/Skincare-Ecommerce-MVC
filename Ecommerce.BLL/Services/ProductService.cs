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
    public class ProductService : IProductService
    {
        private readonly IProductRepo _productRepo;
        public ProductService(IProductRepo repo)
        {
            _productRepo = repo;
        }

        public async Task AddAsync(AddProductDto product)
        {
            var productEntity = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                ImageUrl = product.ImageURL,
                StockQuantity = product.StockQuantity,
                Brand = product.Brand,
                SkinType = product.SkinType,
                IsBestseller = product.IsBestseller,
                IsNew = product.IsNew,
                CateogryId=product.CategoryId

            };

            await _productRepo.AddAsync(productEntity);

            await _productRepo.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
              await _productRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<GetProductDto>> GetAllAsync(int categoryId)
        {
            var products = await _productRepo.GetProductsByCategoryAsync(categoryId);
            if (products == null || !products.Any())
            {
                throw new Exception("No products found");
            }


            IEnumerable<GetProductDto> productDtos = products.Select(p => new GetProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                StockQuantity = p.StockQuantity,
                Brand = p.Brand,
                SkinType = p.SkinType,

                ImageUrl = p.ImageUrl,
                IsBestseller = p.IsBestseller,
                IsNew = p.IsNew,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount
            });

            return productDtos;
        }


        public async Task<IEnumerable<GetProductDto>> GetAllAsync()
        {
            var products = await _productRepo.GetAllAsync();

            if (products == null || !products.Any())
            {
                return Enumerable.Empty<GetProductDto>();
            }

            return products.Select(p => new GetProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                StockQuantity = p.StockQuantity,
                Brand = p.Brand,
                SkinType = p.SkinType,
                ImageUrl = p.ImageUrl,
                IsBestseller = p.IsBestseller,
                IsNew = p.IsNew,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount
            });
        } // Get Products of all cateogries 


        public async Task SaveUserData()
        {
            await _productRepo.SaveChangesAsync();
        }

        public async Task UpdateAsync(UpdateProductDto product)
        {
            Product p=await _productRepo.GetAsync(product.ProductId);

            if (p != null)
            {
                p.Name = product.Name;
                p.Description = product.Description;
                p.Price = product.Price;
                p.StockQuantity = product.StockQuantity;
                p.ImageUrl = product.ImageUrl;
                p.Brand = product.Brand;
                p.SkinType = product.SkinType;
                await _productRepo.UpdateAsync(p);
            }
            else throw new Exception("Product not found");

            await _productRepo.UpdateAsync(p);
        }

        public async Task<GetProductDto?> GetByIdAsync(int id)
        {
            var product = await _productRepo.GetAsync(id);
            if (product == null) throw new Exception("Product not found");

            return new GetProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                StockQuantity = product.StockQuantity,
                Brand = product.Brand,
                SkinType = product.SkinType,
                ImageUrl=product.ImageUrl,
                IsBestseller = product.IsBestseller,
                IsNew = product.IsNew,
                Rating = product.Rating,
                ReviewCount = product.ReviewCount,
                CateogryId= product.CateogryId
            };
        }

        public async Task<IEnumerable<GetProductDto>> SearchAsync(string query)
        {

            if (string.IsNullOrWhiteSpace(query))
            {
                return Enumerable.Empty<GetProductDto>();
            }


            var matched = await _productRepo.SearchByNameAsync(query);


            return matched.Select(p => new GetProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                StockQuantity = p.StockQuantity,
                Brand = p.Brand,
                SkinType = p.SkinType,
                ImageUrl = p.ImageUrl,
                IsBestseller = p.IsBestseller,
                IsNew = p.IsNew,
                Rating = p.Rating,
                ReviewCount = p.ReviewCount
            });


        }


    }
}
