using Eag.BurgerHub.Api.Models;
using Eag.BurgerHub.BusinessLayer.Abstract;
using Eag.BurgerHub.DataAccesLayer.Concrete;
using Eag.BurgerHub.DtoLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Eag.BurgerHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : ControllerBase
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet]
        public IActionResult GetBasketByMenuTableId(int id)
        {
            return Ok(_basketService.TGetBasketByMenuTableNumber(id));
        }
        [HttpGet("BasketListByMenuTableWithProductName")]
        public IActionResult BasketListByMenuTableWithProductName(int id)
        {
            using var context = new BurgerHubContext();
            var values = context.Baskets.Include(x => x.Product).Where(y => y.MenuTableId == id).Select(z => new ResultBasketListWithProducts
            {
                BasketId = z.Id,
                Count = z.Count,
                MenuTableId = z.MenuTableId,
                Price = z.Price,
                ProductId = z.ProductId,
                TotalPrice = z.TotalPrice,
                ProductName = z.Product.Name
            }).ToList();
            return Ok(values);
        }
        [HttpPost]
        public IActionResult CreateBasket(CreateBasketDto dto)
        {
            using var context = new BurgerHubContext();
            _basketService.TAdd(new EntityLayer.Entities.Basket()
            {
                ProductId = dto.ProductId,
                Count = 1,
                MenuTableId = dto.MenuTableId,
                Price = context.Products.Where(x => x.Id == dto.ProductId).Select(y => y.Price).FirstOrDefault(),
                TotalPrice = dto.TotalPrice,
            });
            return Ok();
        }
        [HttpDelete]
        public IActionResult DeleteBasket(int id)
        {
            var value = _basketService.TGetById(id);
            _basketService.TDelete(value);
            return Ok("Silme işlemi başarılı");
        }
        [HttpDelete("DeleteByMenuTable/{menuTableId}")]
        public IActionResult DeleteBasketByMenuTable(int menuTableId)
        {
            _basketService.TDeleteBasketByMenuTableId(menuTableId);
            return Ok("Tabloya ait tüm ürünler başarıyla silindi");
        }
        [HttpDelete("TotalPriceByMenuTableId/{menuTableId}")]
        public IActionResult TotalPriceBaske(int menuTableId)
        {
           return Ok(_basketService.TTotalPriceBasketByMenuTableId(menuTableId));
        }
    }
}
