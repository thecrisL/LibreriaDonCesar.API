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
    public class PresentationRepository
    {
        private readonly string _connectionString;

        public PresentationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<Presentation>>> GetAllAsync()
        {
            var presentation = new List<Presentation>();

            var response = new RepositoryResponse<IEnumerable<Presentation>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllPresentation", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            presentation.Add(new Presentation
                            {
                                Id = (int)reader["Id"],
                                PresentationName = reader["PresentationName"].ToString()!,
                                Amount = (decimal)reader["Amount"],
                                UnitMeasureId = (int)reader["UnitMeasureId"],
                                UnitFactor = reader["UnitFactor"].ToString()!,
                                State = (bool)reader["State"]

                            });
                        }
                    }
                    response.Data = presentation;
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
