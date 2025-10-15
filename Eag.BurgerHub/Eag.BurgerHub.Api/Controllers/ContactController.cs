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
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;
        private readonly IMapper _mapper;

        public ContactController(IContactService contactService, IMapper mapper)
        {
            _contactService = contactService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ContactList()
        {
            return Ok(_mapper.Map<List<ResultContactDto>>(_contactService.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdContact(int id)
        {
            return Ok(_mapper.Map<ResultContactDto>(_contactService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteContact(int id)
        {
            _contactService.TDelete(_contactService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateContact(CreateContactDto dto)
        {
            _contactService.TAdd(_mapper.Map<Contact>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateContact(ResultContactDto dto)
        {
            _contactService.TUpdate(_mapper.Map<Contact>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
