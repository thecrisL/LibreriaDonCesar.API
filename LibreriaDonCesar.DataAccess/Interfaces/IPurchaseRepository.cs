using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IPurchaseRepository
    {
        Task<RepositoryResponse<IEnumerable<Purchase>>> GetAllAsync();
        /*Task<Purchase> GetIdAsync(int id);
        Task<bool> AddAsync(Purchase purchase);
        Task<bool> UpdateAsync(Purchase purchase);
        Task<bool> DeactiveAsync(int id);*/
    }
}
