using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface ISubCategoryRepository
    {
        Task<RepositoryResponse<IEnumerable<SubCategory>>> GetAllAsync();
        /*Task<SubCategory> GetIdAsync(int id);
        Task<bool> AddAsync(SubCategory subCategory);
        Task<bool> UpdateAsync(SubCategory subCategory);
        Task<bool> DeactiveAsync(int id);*/
    }
}
