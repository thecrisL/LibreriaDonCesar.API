using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Attribute = LibreriaDonCesar.Core.Entities.Attribute;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IAttributeRepository
    {
        Task<RepositoryResponse<IEnumerable<Attribute>>> GetAllAsync();
        //Task<Attribute> GetIdAsync(int id);
        //Task<bool> AddAsync(Attribute attribute);
        //Task<bool> UpdateAsync(Attribute attribute);
        //Task<bool> DeactiveAsync(int id);
    }
}
