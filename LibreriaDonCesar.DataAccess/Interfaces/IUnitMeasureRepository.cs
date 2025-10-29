using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IUnitMeasureRepository
    {
        Task<RepositoryResponse<IEnumerable<UnitMeasure>>> GetAllAsync();
        /*Task<UnitMeasure> GetIdAsync(int id);
        Task<bool> AddAsync(UnitMeasure unitMeasure);
        Task<bool> UpdateAsync(UnitMeasure unitMeasure);
        Task<bool> DeactiveAsync(int id);*/
    }
}
