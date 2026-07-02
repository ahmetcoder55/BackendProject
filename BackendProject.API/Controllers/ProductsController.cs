using BackendProject.Business.Abstract;
using BackendProject.Entities.Concrete;
using BackendProject.Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BackendProject.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController:ControllerBase
    {
        private readonly IServiceManager _manager;

        public ProductsController(IServiceManager manager)
        {
            _manager = manager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products=await _manager.Products.GetAllProductsAsync();
            return Ok(products);
        }
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto productDto)
        {
            if(productDto is null)
            {
                return BadRequest();
            }
          
           await _manager.Products.CreateProductAsync(new Entities.Concrete.Product
            {
                Name=productDto.Name,
                Price=productDto.Price,
                Description=productDto.Description,
                Stock=productDto.Stock,
            });
            return Created();

        }
        [HttpPut]
        public async Task<IActionResult> Update(Product product)
        {
            await _manager.Products.UpdateProductAsync(product);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _manager.Products.DeleteProductAsync(id);
            return NoContent();
        }

       [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _manager.Products.GetProductByIdAsync(id);
            if (product == null) 
            {
                return NotFound($"{id} numaralı ürün bulunamadı."); // 404 NotFound
            }
            return Ok(product);
        }
    }
}