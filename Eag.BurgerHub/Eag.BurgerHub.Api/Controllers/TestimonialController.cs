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
    public class TestimonialController : ControllerBase
    {
        private readonly ITestimonialService _testimonialService;    
        private readonly IMapper _mapper;

        public TestimonialController(ITestimonialService testimonialService, IMapper mapper)
        {
            _testimonialService = testimonialService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult TestimonialList()
        {
            return Ok(_mapper.Map<List<ResultTestimonialDto>>(_testimonialService.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdTestimonial(int id)
        {
            return Ok(_mapper.Map<ResultTestimonialDto>(_testimonialService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteTestimonial(int id)
        {
            _testimonialService.TDelete(_testimonialService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateTestimonial(CreateTestimonialDto dto)
        {
            _testimonialService.TAdd(_mapper.Map<Testimonial>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateTestimonial(ResultTestimonialDto dto)
        {
            _testimonialService.TUpdate(_mapper.Map<Testimonial>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
