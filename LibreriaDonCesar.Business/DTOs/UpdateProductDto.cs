using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Business.DTOs
{
    public class UpdateProductDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "El nombre del product  debe tener entre 5 y 100 caracteres.")]
        public string ProductName { get; set; } = string.Empty;
        [StringLength(200, ErrorMessage = "La descripcion no debe tener mas de 500 caracteres.")]
        public string Description { get; set; } = string.Empty;
      //  public decimal Price { get; set; }
        public int Stock { get; set; }
        [Required]
        public bool State { get; set; }
    }
}
