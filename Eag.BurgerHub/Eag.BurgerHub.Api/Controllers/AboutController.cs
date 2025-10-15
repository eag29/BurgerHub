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
    public class AboutController : ControllerBase
    {
        private readonly IAboutService _aboutService;
        private readonly IMapper _mapper;

        public AboutController(IAboutService aboutService, IMapper mapper)
        {
            _aboutService = aboutService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult AboutList()
        {
            var values = _aboutService.TGetAll();
            return Ok(_mapper.Map<List<ResultAboutDto>>(values));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdAbout(int id)
        {
            var value = _aboutService.TGetById(id);
            return Ok(_mapper.Map<ResultAboutDto>(value));
        }
        [HttpDelete]
        public IActionResult DeleteAbout(int id)
        {
            var value = _aboutService.TGetById(id);
            _aboutService.TDelete(value);
            return Ok("Silme Başarılı");
        }
        [HttpPost]
        public IActionResult CreateAbout(CreateAboutDto dto)
        {
            var value = _mapper.Map<About>(dto);
            _aboutService.TAdd(value);
            return Ok("Ekleme Başarılı");
        }
        [HttpPut]
        public IActionResult UpdateAbout(ResultAboutDto dto)
        {
            var value = _mapper.Map<About>(dto);
            _aboutService.TUpdate(value);
            return Ok("Güncelleme Başarılı");
        }
    }
}
