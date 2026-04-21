using AutoMapper;
using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using ERP.Infrastructure.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Service
{
    public class ProductService(IProductRepository repository,IMapper mapper) : IProductService
    {
      public async Task<int> AddAsync(ProductRequest product)
        {
            var Product = mapper.Map<Product>(product);
          return  await repository.AddAsync(Product);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductResponse>> GetAllAsync()
        {
            var products = await repository.GetAllAsync();
            return  mapper.Map<IEnumerable<ProductResponse>>(products);
        }

        public async Task<IEnumerable<ProductResponse>> GetByBrandIdAsync(int TypeId)
        {
            var products = await repository.GetByCategoryIdAsync(TypeId);
            return mapper.Map<IEnumerable<ProductResponse>>(products);
        }

        public async Task<IEnumerable<ProductResponse>> GetByCategoryIdAsync(int categoryId)
        {
           var products = await repository.GetByCategoryIdAsync(categoryId);
            return mapper.Map<IEnumerable<ProductResponse>>(products);
            
        }

        public async Task<ProductResponse> GetByIdAsync(int id)
        {
            var product =await repository.GetByIdAsync(id);
            return mapper.Map<ProductResponse>(product);
        }

        public async Task<int> UpdateAsync(int id,ProductRequest product)
        {
           var p= mapper.Map<Product>(product);
           return await repository.UpdateAsync(id,p);
        }
    }
}
