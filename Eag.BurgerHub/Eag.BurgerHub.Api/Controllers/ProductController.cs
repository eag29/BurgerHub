using AutoMapper;
using Eag.BurgerHub.BusinessLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Concrete;
using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.EntityLayer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eag.BurgerHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;

        public ProductController(IProductService productService, IMapper mapper)
        {
            _productService = productService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            return Ok(_mapper.Map<List<ResultProductDto>>(_productService.TGetAll()));
        }
        [HttpGet("ProductListWithCategory")]
        public IActionResult ProductListWithCategory()
        {
            var context = new BurgerHubContext();
            var values = context.Products.Include(x => x.Category);
            var items = _mapper.Map<List<ResultProductWithCategory>>(values);
            return Ok(items.ToList());
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdProduct(int id)
        {
            return Ok(_mapper.Map<ResultProductDto>(_productService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            _productService.TDelete(_productService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto dto)
        {
            _productService.TAdd(_mapper.Map<Product>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateProduct(ResultProductDto dto)
        {
            _productService.TUpdate(_mapper.Map<Product>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
        [HttpGet("GetLast9Products")]
        public IActionResult GetLast9Products()
        {
            return Ok(_productService.TGetLast9Products());
        }
        [HttpGet("ProductCount")]
        public IActionResult ProductCount()
        {
            return Ok(_productService.TProductCount());
        }
        [HttpGet("ProductCountByCategoryNameHamburger")]
        public IActionResult ProductCountByCategoryNameHamburger()
        {
            return Ok(_productService.TProductCountByCategoryNameHamburger());
        }
        [HttpGet("ProductCountByCategoryNameDrink")]
        public IActionResult ProductCountByCategoryNameDrink()
        {
            return Ok(_productService.TProductCountByCategoryNameDrink());
        }
        [HttpGet("TotalPriceByDrinkCategory")]
        public IActionResult TotalPriceByDrinkCategory()
        {
            return Ok(_productService.TTotalPriceByDrinkCategory());
        }
        [HttpGet("TotalPriceBySaladCategory")]
        public IActionResult TTotalPriceBySaladCategory()
        {
            return Ok(_productService.TTotalPriceBySaladCategory());
        }
        [HttpGet("GetProductsWithCategories")]
        public IActionResult TGetProductsWithCategories()
        {
            return Ok(_productService.TGetProductsWithCategories());
        }
        [HttpGet("ProductPriceAvg")]
        public IActionResult ProductPriceAvg()
        {
            return Ok(_productService.TProductPriceAvg());
        }
        [HttpGet("ProductAvgByHamburger")]
        public IActionResult ProductAvgByHamburger()
        {
            return Ok(_productService.TProductAvgByHamburger());
        }
        [HttpGet("ProductNameByMinPrice")]
        public IActionResult ProductNameByMinPrice()
        {
            return Ok(_productService.TProductNameByMinPrice());
        }
        [HttpGet("ProductNameByMaxPrice")]
        public IActionResult ProductNameByMaxPrice()
        {
            return Ok(_productService.TProductNameByMaxPrice());
        }
    }
}
