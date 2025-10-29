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
    public class BrandRepository : IBrandRepository
    {
        //Cmpo global para capturar la cadena de conexión a la base de datos    
        private readonly string _connectionString;

        //Constructor del repositorio
        public BrandRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }


        //Metodo para obtener una lista de categorias, y retorna un objeto de tipo RepositoryResponse
        public async Task<RepositoryResponse<IEnumerable<Brand>>> GetAllAsync()
        {
            var brands = new List<Brand>();
            //Instancia de objeto RepositoryResponse que se retornará
            var response = new RepositoryResponse<IEnumerable<Brand>>();

            try
            {

                //Conexión a la BD
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllBrand", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            brands.Add(new Brand
                            {
                                Id = (int)reader["Id"],
                                BrandName = reader["ArticleName"].ToString()!,
                                State = (bool)reader["State"]

                            });
                        }
                    }
                    response.Data = brands;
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
