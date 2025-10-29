using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Core.Entities
{
    public class InventoryWriteOff
    {
        public required int Id { get; set; }
        public decimal Quantity { get; set; }
        public string? Reason { get; set; }
        public DateTime Date { get; set; }
        public int ProductId { get; set; }
    }
}
