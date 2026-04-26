using CRUDRestApi.Core.Interfaces.IServices;
using CRUDRestApi.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CRUDRestApi.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageIndex = 1)
        {
            var result = await _productService.GetProducts(pageIndex);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _productService.GetById(id);
            return Ok(result);
        }
    }
}
