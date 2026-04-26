using AutoMapper;
using CRUDRestApi.Core.Dtos.Products;
using CRUDRestApi.Core.Entites;
using CRUDRestApi.Core.Errors;
using CRUDRestApi.Core.Interfaces;
using CRUDRestApi.Core.Interfaces.IServices;
using CRUDRestApi.Core.Specification;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUDRestApi.Core.Services
{
    public class ProductService : IProductService
    {
        private readonly IRepository<AppProduct> _productRepo;
        private readonly IMapper _mapper;
        public ProductService(IRepository<AppProduct> productRepo, IMapper mapper)
        {
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<ProductDto> GetById(int Id)
        {
            var product = await _productRepo.GetById(Id);
            if (product == null)
                throw new NotFoundException($"Товар з ID {Id} не знайдено");
            return _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetProducts(int pageIndex)
        {
            int pageSize = 10;
            int skip = (pageIndex - 1) * pageSize;
            var result = await _productRepo.GetListBySpec(new ProductSpecification.GetListWithPagination(skip , pageSize));
            return result.Select(a => _mapper.Map<ProductDto>(a));
        }

    }
}
