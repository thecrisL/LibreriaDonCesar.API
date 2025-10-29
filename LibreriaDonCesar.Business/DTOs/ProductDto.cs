using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Business.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public required string ProductName { get; set; }
        public required string Description { get; set; }
        public bool State { get; set; }
 
    }


}
