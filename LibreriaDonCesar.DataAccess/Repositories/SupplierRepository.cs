using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Repositories
{
    public class SupplierRepository
    {
        private readonly string _connectionString;

        public SupplierRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<Supplier>>> GetAllAsync()
        {
            var supplier = new List<Supplier>();

            var response = new RepositoryResponse<IEnumerable<Supplier>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllSupplier", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            supplier.Add(new Supplier
                            {
                                Id = (int)reader["Id"],
                                SupplierName = reader["SupplierName"].ToString()!,
                                PhoneNumber = reader["PhoneNumber"].ToString()!,
                                Email = reader["Email"].ToString()!,
                                State = (bool)reader["State"],

                            });
                        }
                    }
                    response.Data = supplier;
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
