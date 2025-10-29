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
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<LibreriaDonCesar.Core.Common.RepositoryResponse<IEnumerable<User>>> GetAllAsync()
        {
            var user = new List<User>();

            var response = new LibreriaDonCesar.Core.Common.RepositoryResponse<IEnumerable<User>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllUser", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            user.Add(new User
                            {
                                Id = (int)reader["Id"],
                                UserName = reader["UserName"].ToString()!,
                                Password = reader["Password"].ToString()!,
                                State = (bool)reader["State"],
                            });
                        }
                    }
                    response.Data = user;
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
