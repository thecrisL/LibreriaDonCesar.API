using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using LibreriaDonCesar.DataAccess.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Repositories
{
    public class StockRepository: IStockRepository
    {
        private readonly string _connectionString;

        public StockRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<Stock>>> GetAllAsync()
        {
            var stock = new List<Stock>();

            var response = new RepositoryResponse<IEnumerable<Stock>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllStock", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            stock.Add(new Stock
                            {
                                Id = (int)reader["Id"],
                                ProductId = (int)reader["ProductId"],
                                SupplierId = (int)reader["SupplierId"],
                                BaseQuantity = (int)reader["BaseQuantity"],
                                PurchasePrice = (decimal)reader["PurchasePrice"],
                                SaleNumber = (decimal)reader["SaleNumber"],
                                PurchaseDetailId = (int)reader["PurchaseDetailId"]

                            });
                        }
                    }
                    response.Data = stock;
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
