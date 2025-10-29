using LibreriaDonCesar.Business.DTOs;
using LibreriaDonCesar.Business.Interfaces;
using LibreriaDonCesar.Business.Services;
using LibreriaDonCesar.core.Common;
using LibreriaDonCesar.Core.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibreriaDonCesar.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        //constructor del controlador
        //Inyeccion de dependencias
        public ProductsController(IProductService productService)
        {
            _productService = productService;

        }

        //endpoint para obtener todas las categorias
        [HttpGet]
        public async Task<IActionResult> GetAll()


        {
            var serviceResponse = await _productService.GetAllAsync();

            if (serviceResponse.IsSuccess)
            {
                // mapeo de lps datos recividos ala estructura del Dto a enviar
                // en este caso mapear la estructura de Product a ProductDto usando LINQ

                var productsDtoCollection = serviceResponse.Data.Select(c => new ProductDto

                { 
                    Id = c.Id,
                    ProductName = c.ProductName,
                   
                    Description = c.Description,
                    State = c.State
                });


                //preparamos la respuesta APi response
                var apiResponse = new ApiResponse<IEnumerable<ProductDto>>
                {
                    Data = productsDtoCollection,
                    Meta = new { totalAmount = productsDtoCollection.Count(), message = serviceResponse.Message }
                };


                return Ok(apiResponse);






            }
            
            var unSuccessfulResponse = new UnsuccessfulResponseDto();
            switch (serviceResponse.MessageCode) 
            {
                case MessageCodes.NoData:
                    unSuccessfulResponse.Code = "200";
                    unSuccessfulResponse.Message = "No se encontraron Registros";
                    unSuccessfulResponse.Details = new { info = "Temporalmente no hay registros en la BD" };

                    return Ok(unSuccessfulResponse);

                default:
                    unSuccessfulResponse.Code = "500";
                    unSuccessfulResponse.Message = "Ocurrio un error inesperado ";
                    unSuccessfulResponse.Details = new { info = "Error interno en la aplicacion" };

                    return StatusCode(500, unSuccessfulResponse);
            }


        }


        // enpoint para obtener un producto por su id
        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            //validar que el id cumple con el formato esperado
            if (id <= 0 || id == null)
            {
                var response = new UnsuccessfulResponseDto()
                {
                    Code = "400",
                    Message = "Id proporcionado debe ser mayor a 0",
                    Details = new { info = "Error en el formato del valor enviado" }
                };
                return BadRequest(response);
            }
            var serviceResponse = await _productService.GetByIdAsync(id);

            if (serviceResponse.IsSuccess)
            {
                //mapeo del Dto de la categoria recibida
                var productDto = new ProductDto
                {
                    Id = serviceResponse.Data!.Id,
                    ProductName = serviceResponse.Data!.ProductName,
                    Description = serviceResponse.Data!.Description
                };

                return Ok(productDto);
            }

            switch (serviceResponse.MessageCode)
            {
                case MessageCodes.NotFound:
                    var unsuccessfulResponse = new UnsuccessfulResponseDto
                    {
                        Code = "400",
                        Message = "No se encontro una categoria asociada al Id proporcionado",
                        Details = new { info = serviceResponse.Message ?? "No se encontró el recurso solicitado" }
                    };

                    return BadRequest(unsuccessfulResponse);

                default:
                    unsuccessfulResponse = new UnsuccessfulResponseDto
                    {
                        Code = "500",
                        Message = "Ocurrió un error",
                        Details = new { info = serviceResponse.Message ?? "Error interno no esperado" }
                    };
                    return StatusCode(500, unsuccessfulResponse);

            }
        }

        [HttpGet("byname/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var unSuccessfulResponse = new UnsuccessfulResponseDto();

            if (string.IsNullOrWhiteSpace(name))
            {
                unSuccessfulResponse.Code = "400";
                unSuccessfulResponse.Message = "El dato proporcionado no es válido";
                unSuccessfulResponse.Details = new { Error = "El Name no puede ser nulo o vacío" };
                return BadRequest(unSuccessfulResponse);
            }

            var serviceResponse = await _productService.GetByNameAsync(name);

            if (serviceResponse.IsSuccess)
            {
                var productDto = new ProductDto
                {
                    Id = serviceResponse.Data!.Id,
                    ProductName = serviceResponse.Data.ProductName,
                    Description = serviceResponse.Data.Description
                };

                return Ok(productDto);
            }

            switch (serviceResponse.MessageCode)
            {
                case MessageCodes.NotFound:
                    unSuccessfulResponse.Code = "404";
                    unSuccessfulResponse.Message = "No se encontró la categoría asociada al valor de Name proporcionado";
                    unSuccessfulResponse.Details = serviceResponse.Details;
                    return NotFound(unSuccessfulResponse);

                default:
                    unSuccessfulResponse.Code = "500";
                    unSuccessfulResponse.Message = serviceResponse.Message ?? "Ocurrió un error inesperado";
                    unSuccessfulResponse.Details = serviceResponse.Details;
                    return StatusCode(500, unSuccessfulResponse);
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] CreateProductDto productDto)
        {
            var serviceResponse = await _productService.CreateAsync(productDto);

            if (serviceResponse.IsSuccess)
            {
                //mapeo del producto recibido a formato de productDto
                var newProductDto = new ProductDto
                {
                    Id = serviceResponse.Data!.Id,
                    ProductName = serviceResponse.Data!.ProductName,
                    Description = serviceResponse.Data!.Description,
                   
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { Id = newProductDto.Id },
                    newProductDto
                );
            }

            var unSuccessfulResponse = new UnsuccessfulResponseDto();

            switch (serviceResponse.MessageCode)
            {
                case MessageCodes.ErrorValidation:
                    unSuccessfulResponse.Code = "400";
                    unSuccessfulResponse.Message = "El nombre de la categoria ya existe";
                    unSuccessfulResponse.Details = new { info = "No se puede duplicar un nombre de categoria" };

                    return BadRequest(unSuccessfulResponse);

                default:
                    unSuccessfulResponse.Code = "500";
                    unSuccessfulResponse.Message = "Ocurrio un error inesperado";
                    unSuccessfulResponse.Details = new { info = "Error interno inesperado" };

                    return BadRequest(unSuccessfulResponse);
            }
        }


        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateProductDto categoryDto)
        {
            var serviceResponse = await _productService.UpdateAsync(id, categoryDto);
            if (serviceResponse.IsSuccess)
            {
                var updatedProductDto = new ProductDto
                {
                    Id = serviceResponse.Data!.Id,
                    ProductName = serviceResponse.Data!.ProductName,
                    Description = serviceResponse.Data!.Description
                };
                return Ok(updatedProductDto);
            }
            var unSuccessfulResponse = new UnsuccessfulResponseDto();
            switch (serviceResponse.MessageCode)
            {
                case MessageCodes.ErrorValidation:
                    unSuccessfulResponse.Code = "400";
                    unSuccessfulResponse.Message = "No se encontro el producto con el Id proporcionado";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Recurso no encontrado" };
                    return BadRequest(unSuccessfulResponse);
                case MessageCodes.Conflict:
                    unSuccessfulResponse.Code = "409";
                    unSuccessfulResponse.Message = "El registro no pudo guardarse por un conflicto";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Hubo conflicto con el nombre del producto no debe duplicarse" };
                    return NotFound(unSuccessfulResponse);

                default:
                    unSuccessfulResponse.Code = "500";
                    unSuccessfulResponse.Message = "Ocurrio un error inesperado";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Error interno inesperado" };
                    return Conflict(unSuccessfulResponse);
            }
        }

    }
}