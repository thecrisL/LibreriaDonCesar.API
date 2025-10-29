using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IProductRepository
    {
        Task<RepositoryResponse<IEnumerable<Product>>> GetAllAsync();
        Task<RepositoryResponse<Product>> GetByIdAsync(int id);

        Task<RepositoryResponse<Product>> AddAsync(Product product);
        
       Task<RepositoryResponse<Product>> GetByName(string name);
        Task GetByNameAsync(string name);

        Task<RepositoryResponse<Product>> UpdateAsync(int id, Product product);
        // Task<bool> AddAsync(Product product);
        //Task<bool> UpdateAsync(Product product);
        //Task<bool> DeactiveAsync(int id);*/
    }
}