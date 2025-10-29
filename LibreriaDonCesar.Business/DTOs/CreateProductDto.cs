using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Business.DTOs
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(100 ,  ErrorMessage ="el nombre del producto no debe exeder los 100 caracteres")]
        public string ProductName { get; set; } = null!;
       // public decimal Price { get; set; }
       // public int Stock { get; set; }
        public int CategoryId { get; set; }
        [StringLength(500, ErrorMessage = "la descripcion no debe exeder los 300 caracteres")]
        public string Description { get; internal set; }

        public bool State { get; set; }
    }
}
