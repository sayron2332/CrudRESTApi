using CRUDRestApi.Core.Dtos.Attributes;


namespace CRUDRestApi.Core.Dtos.Products
{
    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Article { get; set; } = string.Empty;
        public IEnumerable<AttributeValueDto> Attributes { get; set; } = null!;
    }
}
