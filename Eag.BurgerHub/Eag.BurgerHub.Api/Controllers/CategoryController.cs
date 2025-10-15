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
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            _categoryService = categoryService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult CategoryList()
        {
            return Ok(_mapper.Map<List<ResultCategoryDto>>(_categoryService.TGetAll()));
        }
        [HttpGet("CategoryCount")]
        public IActionResult CategoryCount()
        {
            return Ok(_categoryService.TCategoryCount());
        }
        [HttpGet("ActiveCount")]
        public IActionResult ActiveCount()
        {
            return Ok(_categoryService.TActiveCount());
        }
        [HttpGet("PassiveCount")]
        public IActionResult PassiveCount()
        {
            return Ok(_categoryService.TPassiveCount());
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdCategory(int id)
        {
            return Ok(_mapper.Map<ResultCategoryDto>(_categoryService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            _categoryService.TDelete(_categoryService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateCategory(CreateCategoryDto dto)
        {
            dto.Status = true;
            var value = _mapper.Map<Category>(dto);
            _categoryService.TAdd(value);
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateCategory(ResultCategoryDto dto)
        {
            _categoryService.TUpdate(_mapper.Map<Category>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }

        //Catgeory, Contact, About, Booking, Discount, Testimonial, SocialMedia, Slider, Message, Notification, Order, MoneyCase, MoneyCases
    }
}
