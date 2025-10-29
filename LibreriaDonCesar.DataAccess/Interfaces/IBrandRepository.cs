using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IBrandRepository
    {
        Task<RepositoryResponse<IEnumerable<Brand>>> GetAllAsync();
        /*Task<Brand> GetIdAsync(int id);
        Task<bool> AddAsync(Brand brand);
        Task<bool> UpdateAsync(Brand brand);
        Task<bool> DeactiveAsync(int id);*/
    }
} 
