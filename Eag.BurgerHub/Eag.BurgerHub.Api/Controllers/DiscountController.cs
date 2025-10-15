using AutoMapper;
using Eag.BurgerHub.BusinessLayer.Abstract;
using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.EntityLayer.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _DiscountService;
        private readonly IMapper _mapper;

        public DiscountController(IDiscountService DiscountService, IMapper mapper)
        {
            _DiscountService = DiscountService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult DiscountList()
        {
            return Ok(_mapper.Map<List<ResultDiscountDto>>(_DiscountService.TGetAll()));
        }
        [HttpGet("GetListByStatusTrue")]
        public IActionResult GetListByStatusTrue()
        {
            return Ok(_DiscountService.TGetListByStatusTrue());
        }
        [HttpGet("ChangeStatusToTrue/{id}")]
        public IActionResult ChangeStatusToTrue(int id)
        {
            _DiscountService.TChangeStatusToTrue(id);
            return Ok("Ürün indirimi aktif");
        }
        [HttpGet("ChangeStatusToFalse/{id}")]
        public IActionResult ChangeStatusToFalse(int id)
        {
            _DiscountService.TChangeStatusToTrue(id);
            return Ok("Ürün indirimi pasif");
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdDiscount(int id)
        {
            return Ok(_mapper.Map<ResultDiscountDto>(_DiscountService.TGetById(id)));
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDiscount(int id)
        {
            _DiscountService.TDelete(_DiscountService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateDiscount(CreateDiscountDto dto)
        {
            _DiscountService.TAdd(_mapper.Map<Discount>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateDiscount(ResultDiscountDto dto)
        {
            _DiscountService.TUpdate(_mapper.Map<Discount>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
