using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IPurchaseDetailRepository
    {
        Task<RepositoryResponse<IEnumerable<PurchaseDetail>>> GetAllAsync();
        //Task<PurchaseDetail> GetIdAsync(int id);
        //Task<bool> AddAsync(PurchaseDetail purchaseDetail);
        //Task<bool> UpdateAsync(PurchaseDetail purchaseDetail);
        //Task<bool> DeactiveAsync(int id);
    }
}
