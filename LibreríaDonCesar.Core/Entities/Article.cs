using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaDonCesar.Core.Entities
{
    public class Article
    {
        public required int Id { get; set; }
        public string? ArticleName { get; set; }
        public bool State { get; set; }
    }
}
