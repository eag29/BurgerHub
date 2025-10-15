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
    public class SliderController : ControllerBase
    {
        private readonly ISliderService _socialMediaservice;
        private readonly IMapper _mapper;

        public SliderController(ISliderService sliderService, IMapper mapper)
        {
            _socialMediaservice = sliderService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult SliderList()
        {
            return Ok(_mapper.Map<List<ResultSliderDto>>(_socialMediaservice.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdSlider(int id)
        {
            return Ok(_mapper.Map<ResultSliderDto>(_socialMediaservice.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteSlider(int id)
        {
            _socialMediaservice.TDelete(_socialMediaservice.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateSlider(CreateSliderDto dto)
        {
            _socialMediaservice.TAdd(_mapper.Map<Slider>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateSlider(ResultSliderDto dto)
        {
            _socialMediaservice.TUpdate(_mapper.Map<Slider>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
