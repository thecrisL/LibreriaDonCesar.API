using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IColorRepository
    {
        Task<RepositoryResponse<IEnumerable<Color>>> GetAllAsync();
        /*Task<Color> GetIdAsync(int id);
        Task<bool> AddAsync(Color color);
        Task<bool> UpdateAsync(Color color);
        Task<bool> DeactiveAsync(int id);*/
    }
}
