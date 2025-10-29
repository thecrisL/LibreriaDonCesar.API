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
    public class SubCategoryRepository
    {
        private readonly string _connectionString;

        public SubCategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<SubCategory>>> GetAllAsync()
        {
            var subCategory = new List<SubCategory>();

            var response = new RepositoryResponse<IEnumerable<SubCategory>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllSubCategory", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            subCategory.Add(new SubCategory
                            {
                                Id = (int)reader["Id"],
                                SubCategoryName = reader["SubCategoryName"].ToString()!,
                                State = (bool)reader["State"],
                                CategoryId = (int)reader["CategoryId"],

                            });
                        }
                    }
                    response.Data = subCategory;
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
