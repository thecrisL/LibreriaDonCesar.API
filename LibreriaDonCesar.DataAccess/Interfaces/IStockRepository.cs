using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IStockRepository
    {
        Task<RepositoryResponse<IEnumerable<Stock>>> GetAllAsync();
        /*Task<Stock> GetIdAsync(int id);
        Task<bool> AddAsync(Stock stock);
        Task<bool> UpdateAsync(Stock stock);
        Task<bool> DeactiveAsync(int id);*/
    }
}
