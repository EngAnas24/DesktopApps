using BLL.IServices;
using DLL.IRepository;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _repo;


        public ProductService(IRepository<Product> repo)
        {
            _repo = repo;
        }


        public async Task<List<Product>> GetAllAsync()
        => await _repo.GetAllAsync();


        public async Task AddAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new Exception("Name is required");


            await _repo.AddAsync(product);
        }


        public async Task UpdateAsync(Product product)
        => await _repo.UpdateAsync(product);


        public async Task DeleteAsync(int id)
        => await _repo.DeleteAsync(id);
    }
}
