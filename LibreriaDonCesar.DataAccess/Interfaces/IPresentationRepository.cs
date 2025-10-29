using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IPresentationRepository
    {
        Task<RepositoryResponse<IEnumerable<Presentation>>> GetAllAsync();
        /*Task<Presentation> GetIdAsync(int id);
        Task<bool> AddAsync(Presentation presentation);
        Task<bool> UpdateAsync(Presentation presentation);
        Task<bool> DeactiveAsync(int id);*/
    }
}
