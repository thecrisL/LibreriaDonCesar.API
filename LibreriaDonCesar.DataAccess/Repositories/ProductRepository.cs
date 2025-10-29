using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using LibreriaDonCesar.DataAccess.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<RepositoryResponse<IEnumerable<Product>>> GetAllAsync()
        {
            var product = new List<Product>();

            var response = new RepositoryResponse<IEnumerable<Product>>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetAllProducts", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;


                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            product.Add(new Product
                            {
                                Id = (int)reader["Id"],
                                ProductName = (string)reader["ProductName"],
                                BrandId = new Brand() { Id = (int)reader["BrandId"] },
                                ColorId = new Color() { Id = (int)reader["ColorId"] },
                                SubCategoryId = new SubCategory() { Id = (int)reader["SubCategory"] },
                                PresentationId = new Presentation { Id = (int)reader["PresentationId"] },
                                Description = reader["Description"].ToString()!,
                                State = (bool)reader["State"]

                            });
                        }
                    }
                    var returnedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);
                    response.Data = product;
                    response.OperationStatusCode = returnedValue;




                }
            }
            catch (SqlException ex)
            {
                response.Data = null;
                response.OperationStatusCode = ex.Number;
                response.Message = ex.Message;
                response.IsSucces = false;

            }
            return response;
        }


        public async Task<RepositoryResponse<Product>> GetByIdAsync(int id)
        {
            var productReturned = new Product();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {

                    SqlCommand cmd = new SqlCommand("USP_GetProductById", connection);

                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

                    using (var reader = await cmd.ExecuteReaderAsync())

                    {
                        if (await reader.ReadAsync())
                        {

                            productReturned.Id = (int)reader["Id"];
                            productReturned.ProductName = reader["ProductName"].ToString()!;
                            productReturned.Description = reader["Description"].ToString()!;
                            productReturned.IsActive = (bool)reader["IsActive"];


                        }

                    }


                    // capturamos el cod de return

                    var returnedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);
                    return new RepositoryResponse<Product>
                    {
                        Data = productReturned,
                        OperationStatusCode = returnedValue,







                    };

                }
            }
            catch (SqlException ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = ex.Number,
                    Message = ex.Message,

                };





                throw;

            }





        }

        public async Task<RepositoryResponse<Product>> GetByNameAsync(string name)

        {
            var category = new Product();
            var response = new RepositoryResponse<Product>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_GetProductByName", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            category.Id = (int)reader["Id"];
                            category.ProductName = reader["ProductName"].ToString()!;
                            category.Description = reader["Description"].ToString()!;
                            category.State = (bool)reader["State"];
                        }

                        else
                        {
                            category = new Product(); // Retornar un objeto Category vacío si no se encuentra ninguna coincidencia
                        }
                    }

                    //capturar codigo de retorno
                    var returnedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);

                    response.Data = category;
                    response.OperationStatusCode = returnedValue;

                    return response;
                }
            }
            catch (SqlException ex)
            {
                response.Data = null;
                response.OperationStatusCode = ex.Number;

                return response;

            }

            catch (Exception ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = -1,
                    Message = ex.Message
                };
            }


        }


        public async Task<RepositoryResponse<Product>> AddAsync(Product product)
        {
            var productReturned = new Product();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    SqlCommand cmd = new SqlCommand("USP_InsertProduct", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@productName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            productReturned.Id = (int)reader["Id"];
                            productReturned.ProductName = (string)reader["CategoryName"];
                            productReturned.Description = (string)reader["Description"];
                            productReturned.State = (bool)reader["State"];
                        }
                    }

                    //capturar codigo de retorno
                    var retornedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);

                    return new RepositoryResponse<Product>
                    {
                        Data = productReturned,
                        OperationStatusCode = retornedValue,
                    };
                }
            }
            catch (SqlException ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = ex.Number,
                    Message = ex.Message
                };

            }

            catch (Exception ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = -1,
                    Message = ex.Message
                };
            }



        }

        public async Task<RepositoryResponse<Product>> UpdateAsync(int id, Product product)
        {
            var productUpdated = new Product();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    SqlCommand cmd = new SqlCommand("USP_UpdateProduct", connection);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Description", product.Description);
                    cmd.Parameters.AddWithValue("@State", product.State);
                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            productUpdated.Id = (int)reader["Id"];
                            productUpdated.ProductName = (string)reader["productName"].ToString()!;
                            productUpdated.Description = (string)reader["Description"].ToString()!;
                            productUpdated.State = (bool)reader["State"];
                        }
                    }

                    var retornedValue = Convert.ToInt32(cmd.Parameters["@ReturnValue"].Value);

                    return new RepositoryResponse<Product>
                    {
                        Data = productUpdated,
                        OperationStatusCode = retornedValue,
                    };

                }
            }
            catch (SqlException ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = ex.Number,
                    Message = ex.Message
                };

            }
            catch (Exception ex)
            {
                return new RepositoryResponse<Product>
                {
                    Data = null,
                    OperationStatusCode = -1,
                    Message = ex.Message
                };
            }
        }

    }
}