using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        Task<RepositoryResponse<IEnumerable<User>>> GetAllAsync();
        /*Task<User> GetIdAsync(int id);
        Task<bool> AddAsync(User user);
        Task<bool> UpdateAsync(User user);
        Task<bool> DeactiveAsync(int id);*/
    }
}
