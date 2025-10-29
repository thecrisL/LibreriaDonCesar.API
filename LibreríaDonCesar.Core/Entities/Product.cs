using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Core.Entities
{
    public class Product
    {
        public  int Id { get; set; }
        public string? ProductName { get; set; }
        public Brand BrandId { get; set; }
        public Color ColorId { get; set; }
        public SubCategory SubCategoryId { get; set; }
        public Presentation PresentationId { get; set; }
        public string? Description { get; set; }
        public bool State {  get; set; }
        public bool IsActive { get; set; }
    }
}
