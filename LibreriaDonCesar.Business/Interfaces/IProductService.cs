using LibreriaDonCesar.Business.DTOs;
using LibreriaDonCesar.core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Business.Interfaces
{
    public interface IProductService
    {
        Task<ServiceResponse<IEnumerable<Product>>> GetAllAsync();
        Task<ServiceResponse<Product>> GetByIdAsync(int ids); // Asegúrate de que este método esté definido
        Task<ServiceResponse<Product>> GetByNameAsync(string name);
        Task<ServiceResponse<Product>> UpdateAsync(int id, UpdateProductDto productDto);
        Task<ServiceResponse<Product>> CreateAsync(CreateProductDto newProduct);
    }
}
