using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LibreriaDonCesar.Business.DTOs;
using LibreriaDonCesar.Business.Interfaces;
using LibreriaDonCesar.core.Common;
using LibreriaDonCesar.Core.Common;

namespace LibreriaDonCesar.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        //Constructor del controlador
        //Inyeccion de dependencia del CategoryService
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        //Endpoints
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var serviceResponse = await _categoryService.GetAllAsync();

            if (serviceResponse.IsSuccess)
            {
                //Mapeo de los datos recibidos a la estructura del Dto a enviar
                //En este caso mapear la estructura Category a CategoryDto usando LINQ
                var categoriesDtoCollection = serviceResponse.Data.Select( c => new CategoryDto
                {
                    Id = c.Id,
                    CategoryName=c.CategoryName,
                    Description=c.Description,

                });

                //Preparamos la repuesta ApiResponse
                var apiResponse = new ApiResponse<IEnumerable<CategoryDto>>
                {
                    Data = categoriesDtoCollection,
                    Meta = new { totalAmount = categoriesDtoCollection.Count(), message=serviceResponse.Message }
                };

                return Ok(apiResponse);
            }

            var unsuccessfulResponse = new UnsuccessfulResponseDto();

           switch (serviceResponse.MessageCode)
            {
                case MessageCodes.NoData:
                    unsuccessfulResponse.Code = "200";
                    unsuccessfulResponse.Message = "No se encontraron registros";
                    unsuccessfulResponse.Details = new { info = "Temporalmente no hay registros en la BD" };

                    return Ok(unsuccessfulResponse);

                default:
                     unsuccessfulResponse.Code = "500";
                     unsuccessfulResponse.Message = "Ocurrió un error inesperado";
                     unsuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Error interno en la aplicación" };

                     return StatusCode(500,unsuccessfulResponse);


            }
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetById(int id)
        {
            //validar que el id cumple con el formato esperado
            if (id<=0 || id==null)
            {
                var response = new UnsuccessfulResponseDto()
                {
                    Code = "400",
                    Message = "Id proporcionado debe ser mayor a 0",
                    Details = new { info = "Error en el formato del valor enviado" }
                };
                return BadRequest(response);
            }
            var serviceResponse = await _categoryService.GetByIdAsync(id);

            if (serviceResponse.IsSuccess)
            {
                //mapeo del Dto de la categoria recibida
                var categoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data!.Id,
                    CategoryName = serviceResponse.Data!.CategoryName,
                    Description = serviceResponse.Data!.Description
                };

                return Ok(categoryDto);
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
                        Message =  "Ocurrió un error",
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

            var serviceResponse = await _categoryService.GetByNameAsync(name);

            if (serviceResponse.IsSuccess)
            {
                var categoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data!.Id,
                    CategoryName = serviceResponse.Data.CategoryName,
                    Description = serviceResponse.Data.Description
                };

                return Ok(categoryDto);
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
        public async Task<IActionResult> AddAsync([FromBody] CreateCategoryDto categoryDto)
        {
            var serviceResponse = await _categoryService.CreateAsync(categoryDto);

            if (serviceResponse.IsSuccess)
            {
                var newCategoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data!.Id,
                    CategoryName = serviceResponse.Data!.CategoryName,
                    Description = serviceResponse.Data!.Description,
                    State = serviceResponse.Data!.State
                };

                return CreatedAtAction(
                    nameof(GetById),
                    new { Id = newCategoryDto.Id },
                    newCategoryDto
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

        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCategoryDto categoryDto)
        {

            var serviceResponse = await _categoryService.UpdateAsync(id, categoryDto);
            if (serviceResponse.IsSuccess)
            {
                var updatedCategoryDto = new CategoryDto
                {
                    Id = serviceResponse.Data!.Id,
                    CategoryName = serviceResponse.Data!.CategoryName,
                    Description = serviceResponse.Data!.Description
                };
                return Ok(updatedCategoryDto);
            }
            var unSuccessfulResponse = new UnsuccessfulResponseDto();
            switch (serviceResponse.MessageCode)
            {
                case MessageCodes.ErrorValidation:
                    unSuccessfulResponse.Code = "400";
                    unSuccessfulResponse.Message = "No se encontro categoria con el Id proporcionado";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Recurso no encontrado" };
                    return BadRequest(unSuccessfulResponse);
                case MessageCodes.Conflict:
                    unSuccessfulResponse.Code = "409";
                    unSuccessfulResponse.Message = "El registro no pudo guardarse por un conflicto";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Hubo conflicto con el nombre de categoria, no debe duplicarse" };
                    return NotFound(unSuccessfulResponse);

                default:
                    unSuccessfulResponse.Code = "500";
                    unSuccessfulResponse.Message = "Ocurrio un error inesperado";
                    unSuccessfulResponse.Details = new { info = serviceResponse.Message ?? "Error interno inesperado" };
                    return StatusCode(500, unSuccessfulResponse);
            }

        }

    }
}
