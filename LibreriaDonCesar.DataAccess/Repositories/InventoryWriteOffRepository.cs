using LibreriaDonCesar.Core.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibreriaDonCesar.Core.Entities;
using LibreriaDonCesar.DataAccess.Interfaces;

namespace LibreriaDonCesar.DataAccess.Repositories
{
    public class InventoryWriteOffRepository : IInventoryWriteOffRepository
    {
        private readonly string _connectionString;

        public InventoryWriteOffRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<InventoryWriteOff>>> GetAllAsync()
        {
            var inventoryWriteOff = new List<InventoryWriteOff>();

            var response = new RepositoryResponse<IEnumerable<InventoryWriteOff>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllInventoryWriteOff", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            inventoryWriteOff.Add(new InventoryWriteOff
                            {
                                Id = (int)reader["Id"],
                                Quantity = (decimal)reader["Quantity"],
                                Reason = reader["Reason"]?.ToString(),
                                Date = (DateTime)reader["Date"],
                                ProductId = (int)reader["ProductId"]

                            });
                        }
                    }
                    response.Data = inventoryWriteOff;
                    response.OperationStatusCode = 0;


                }
            }
            catch (SqlException ex)
            {
                response.Data = null;
                response.OperationStatusCode = ex.Number;
            }
            return response;
        }
    }
}
