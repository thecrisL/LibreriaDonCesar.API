using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Interfaces
{
    public interface IInventoryWriteOffRepository
    {
        Task<RepositoryResponse<IEnumerable<InventoryWriteOff>>> GetAllAsync();
        /*Task<InventoryWriteOff> GetIdAsync(int id);
        Task<bool> AddAsync(InventoryWriteOff inventoryWriteOff);
        Task<bool> UpdateAsync(InventoryWriteOff inventoryWriteOff);
        Task<bool> DeactiveAsync(int id);*/
    }
}
