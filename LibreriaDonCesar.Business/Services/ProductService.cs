using LibreriaDonCesar.Business.DTOs;
using LibreriaDonCesar.Business.Interfaces;
using LibreriaDonCesar.core.Common;
using LibreriaDonCesar.Core.Common;
using LibreriaDonCesar.Core.Entities;
using LibreriaDonCesar.DataAccess.Interfaces;
using LibreriaDonCesar.DataAccess.Repositories;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        //constructor del servicio
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ServiceResponse<IEnumerable<Product>>> GetAllAsync()
        {
            // programar la logica de negocio relacionada a productos
            var result = await _productRepository.GetAllAsync();
            {
                if (result.OperationStatusCode == 0)
                {
                    return new ServiceResponse<IEnumerable<Product>>()
                    {
                        Data = result.Data,
                        IsSuccess = true,
                        MessageCode = MessageCodes.Success,
                        Message = "Operación exitosa"
                    };
                }

                var messageCode = new MessageCodes();
               // string message;
                switch (result.OperationStatusCode)
                {
                    case 50037:
                        return new ServiceResponse<IEnumerable<Product>>
                        {
                            Data = result.Data,
                            IsSuccess = true,
                            MessageCode = MessageCodes.NoData,
                            Message = "No se encontraron productos"
                        };
                    default:
                        return new ServiceResponse<IEnumerable<Product>>
                        {
                            Data = result.Data,
                            IsSuccess = false,
                            MessageCode = MessageCodes.ErrorDataBase,
                            Message = "Ocurrio un error no inesperado"
                        };
                }
            }
        }

        public async Task<ServiceResponse<Product>> GetByIdAsync(int id)
           
        {
            var repoResponse = await _productRepository.GetByIdAsync(id);

            try
            {
                if (repoResponse.OperationStatusCode == 0)
                {
                    return new ServiceResponse<Product>
                    {
                        Data = repoResponse.Data,
                        IsSuccess = true,
                        MessageCode = MessageCodes.Success,
                        Message = repoResponse.Message?? "Operacion exitosa"
                    };
                }
                switch (repoResponse.OperationStatusCode)
                {
                    case 50028:
                        return new ServiceResponse<Product>
                        {
                            Data = null,
                            IsSuccess = false,
                            MessageCode = MessageCodes.NotFound,
                            Message = repoResponse.Message ??  "No se encontro registro asociado al id proporcionado"
                        };

                    default:
                        return new ServiceResponse<Product>
                        {
                            Data = null,
                            IsSuccess = false,
                            MessageCode = MessageCodes.NotFound,
                            Message =repoResponse.Message?? "Ocurrio un error inesperado"
                        };
                }
            }
            catch (Exception)
            {
                return new ServiceResponse<Product>
                {
                    Data = null,
                    IsSuccess = false,
                    MessageCode = MessageCodes.ErrorDataBase,
                    Message = "Ocurrio un error inesperado"
                };

            }
        }

      public async Task<ServiceResponse<Product>> GetByNameAsync(string name)
        {
            var result = await _productRepository.GetByName(name);

            if (result.OperationStatusCode == 0)
            {
                return new ServiceResponse<Product>
                {
                    Data = result.Data,
                    IsSuccess = true,
                    MessageCode = MessageCodes.Success,
                    Message = "Operacion exitosa"
                };
            }

            var messageCode = new MessageCodes();
            var message = string.Empty;


            switch (result.OperationStatusCode)
            {
                case 50056:
                    messageCode = MessageCodes.NotFound;
                    message = "No existe el producto";
                    break;

                default:

                    messageCode = MessageCodes.ErrorDataBase;
                    message = "Error en la base de datos al obtener el producto.";
                    break;


            }

            return new ServiceResponse<Product>
            {
                Data = null,
                IsSuccess = false,
                MessageCode = messageCode,
                Message = message
            };

        }



        public async Task<ServiceResponse<Product>> CreateAsync(CreateProductDto newProduct)
        {
            try
            {
                var existingProduct = await _productRepository.GetByName(newProduct.ProductName); // Cambiado GetByNameAsync a GetByName

                if (existingProduct.Data!.Id != 0 && !existingProduct.Data.ProductName.IsNullOrEmpty())
                {
                    return new ServiceResponse<Product>
                    {
                        Data = null,
                        IsSuccess = false,
                        MessageCode = MessageCodes.ErrorValidation,
                        Message = "Existe un registro con el nombre proporcionado"
                    };
                }

                //mapeo
                var product = new Product()
                {
                    ProductName = newProduct.ProductName,
                    Description = newProduct.Description
                };

                //llamado al metodo de repo
                var result = await _productRepository.AddAsync(product);

                return new ServiceResponse<Product>
                {
                    Data = result.Data,
                    IsSuccess = true,
                    MessageCode = MessageCodes.Success,
                    Message = "Registro creado con exito",
                };
            }
            catch (Exception)
            {
                return new ServiceResponse<Product>
                {
                    Data = null,
                    IsSuccess = false,
                    MessageCode = MessageCodes.ErrorDataBase,
                    Message = "Ocurrio un error inesperado",

                };

            }
        }

        public async Task<ServiceResponse<Product>> UpdateAsync(int id, UpdateProductDto product)
        {

            try
            {

                //validar que la product exista segun Id
                var existingIdProduct = await _productRepository.GetByIdAsync(id);

                if (existingIdProduct.Data!.Id == 0 && existingIdProduct.Data.ProductName.IsNullOrEmpty())
                {
                    return new ServiceResponse<Product>
                    {
                        Data = null,
                        IsSuccess = false,
                        MessageCode = MessageCodes.ErrorValidation,
                        Message = "No existe el product con el Id proporcionado"
                    };
                }

                //validar que el nombre del producto no coincida con otro nombre existente
                var existingNameProduct = await _productRepository.GetByName(product.ProductName);
                if (existingNameProduct.Data!.ProductName != null && existingNameProduct.Data.Id != id)
                {
                    return new ServiceResponse<Product>
                    {
                        Data = null,
                        IsSuccess = false,
                        MessageCode = MessageCodes.Conflict,
                        Message = "Ya existe una categoria con el nombre proporcionado. No se debe duplicar el nombre"
                    };
                }

                //mapeo
                var dataProduct = new Product()
                {
                    ProductName = product.ProductName,
                    Description = product.Description,
                    State = product.State,
                };

                //llamado al metodo de repo
                var result = await _productRepository.UpdateAsync(id, dataProduct);

                return new ServiceResponse<Product>
                {
                    Data = result.Data,
                    IsSuccess = true,
                    MessageCode = MessageCodes.Success,
                    Message = "Registro actualizado con exito"
                };
            }
            catch (Exception)
            {
                return new ServiceResponse<Product>
                {
                    Data = null,
                    IsSuccess = false,
                    MessageCode = MessageCodes.ErrorDataBase,
                    Message = "Ocurrio un error inesperado",
                };
            }

        }


    }
}
