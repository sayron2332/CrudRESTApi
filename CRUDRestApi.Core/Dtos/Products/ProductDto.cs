using CRUDRestApi.Core.Dtos.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Dtos.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Article { get; set; } = string.Empty;
        public IEnumerable<AttributeValueDto> Attributes { get; set; } = null!;
    }
}
