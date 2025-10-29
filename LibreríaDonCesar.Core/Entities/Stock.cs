using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Core.Entities
{
    public class Stock
    {
        public required int Id { get; set; }
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public int BaseQuantity { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SaleNumber { get; set; }
        public int PurchaseDetailId { get; set; }   
    }
}
