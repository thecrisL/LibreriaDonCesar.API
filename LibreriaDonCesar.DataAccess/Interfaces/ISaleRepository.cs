using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface ISaleRepository
    {
        Task<RepositoryResponse<IEnumerable<Sale>>> GetAllAsync();
        /*Task<Sale> GetIdAsync(int id);
        Task<bool> AddAsync(Sale sale);
        Task<bool> UpdateAsync(Sale sale);
        Task<bool> DeactiveAsync(int id);*/
    }
}
