/*using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using LibreriaDonCesar.DataAccess.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Attribute = LibreriaDonCesar.Core.Entities.Attribute;

namespace LibreriaDonCesar.DataAccess.Repositories
{
    public class AttributeRepository : IAttributeRepository
    {
        //Cmpo global para capturar la cadena de conexión a la base de datos    
        private readonly string _connectionString;

        //Constructor del repositorio
        public AttributeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }


        //Metodo para obtener una lista de categorias, y retorna un objeto de tipo RepositoryResponse
        public async Task<RepositoryResponse<IEnumerable<Attribute>>> GetAllAsync()
        {
            var attributes = new List<Attribute>();
            //Instancia de objeto RepositoryResponse que se retornará
            var response = new RepositoryResponse<IEnumerable<Article>>();

            try
            {

                //Conexión a la BD
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllArticles", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            attributes.Add(new Attribute
                            {
                                Id = (int)reader["Id"],
                                AttributeName = reader["AttributeName"].ToString()!,

                            });
                        }
                    }
                    response.Data = (IEnumerable<Article>?)attributes;
                    response.OperationStatusCode = 0;
                    response.MessageCode = "Operación exitosa";
                    response.IsSuccess = true;

                }
            }
            catch (SqlException ex)
            {
                response.Data = null;
                response.OperationStatusCode = ex.Number;
                response.MessageCode = ex.Message;
                response.IsSuccess = false;

                throw;
            }
            return response;
        }
    }
}*/
