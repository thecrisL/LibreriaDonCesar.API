using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface ISaleDetailRepository
    {
        Task<RepositoryResponse<IEnumerable<SaleDetail>>> GetAllAsync();
        /*Task<SaleDetail> GetIdAsync(int id);
        Task<bool> AddAsync(SaleDetail saleDetail);
        Task<bool> UpdateAsync(SaleDetail saleDetail);
        Task<bool> DeactiveAsync(int id);*/
    }
}
