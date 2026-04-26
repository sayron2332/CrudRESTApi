using CRUDRestApi.Core.Dtos.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Interfaces.IServices
{
    public interface IProductService
    {
        public Task<IEnumerable<ProductDto>> GetProducts(int pageIndex);
        public Task<ProductDto> GetById(int Id);
    }
}
