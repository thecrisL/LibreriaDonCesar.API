using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface ISupplierRepository
    {
        Task<RepositoryResponse<IEnumerable<Supplier>>> GetAllAsync();
        /*Task<Supplier> GetIdAsync(int id);
        Task<bool> AddAsync(Supplier supplier);
        Task<bool> UpdateAsync(Supplier supplier);
        Task<bool> DeactiveAsync(int id);*/
    }
}
