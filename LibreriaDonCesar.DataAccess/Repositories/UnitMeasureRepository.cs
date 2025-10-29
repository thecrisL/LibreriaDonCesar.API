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
    public class UnitMeasureRepository
    {
        private readonly string _connectionString;

        public UnitMeasureRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<UnitMeasure>>> GetAllAsync()
        {
            var unitMeasure = new List<UnitMeasure>();

            var response = new RepositoryResponse<IEnumerable<UnitMeasure>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllUnitMeasure", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            unitMeasure.Add(new UnitMeasure
                            {
                                Id = (int)reader["Id"],
                                UnitMeasureName = reader["UnitMeasureName"].ToString()!,
                               
                            });
                        }
                    }
                    response.Data = unitMeasure;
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
