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
    public class SocialMediaController : ControllerBase
    {
        private readonly ISocialMediaService _socialMediaservice;
        private readonly IMapper _mapper;

        public SocialMediaController(ISocialMediaService socialMediaservice, IMapper mapper)
        {
            _socialMediaservice = socialMediaservice;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult SocialMediaList()
        {
            return Ok(_mapper.Map<List<ResultSocialMediaDto>>(_socialMediaservice.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdSocialMedia(int id)
        {
            return Ok(_mapper.Map<ResultSocialMediaDto>(_socialMediaservice.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteSocialMedia(int id)
        {
            _socialMediaservice.TDelete(_socialMediaservice.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateSocialMedia(CreateSocialMediaDto dto)
        {
            _socialMediaservice.TAdd(_mapper.Map<SocialMedia>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateSocialMedia(ResultSocialMediaDto dto)
        {
            _socialMediaservice.TUpdate(_mapper.Map<SocialMedia>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
