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
    public class MenuTableController : ControllerBase
    {
        private readonly IMenuTableService _MenuTableervice;
        private readonly IMapper _mapper;

        public MenuTableController(IMenuTableService MenuTableervice, IMapper mapper)
        {
            _MenuTableervice = MenuTableervice;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult MenuTableList()
        {
            return Ok(_mapper.Map<List<ResultMenuTableDto>>(_MenuTableervice.TGetAll()));
        }
        [HttpGet("MenuTableCount")]
        public IActionResult MenuTableCount()
        {
            return Ok(_MenuTableervice.TMenuTableCount());
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdMenuTable(int id)
        {
            return Ok(_mapper.Map<ResultMenuTableDto>(_MenuTableervice.TGetById(id)));
        }
        [HttpGet("ChangeMenuTabletatusToTrue/{id}")]
        public IActionResult ChangeMenuTabletatusToTrue(int id)
        {
            _MenuTableervice.TChangeMenuTableStatusToTrue(id);
            return Ok("İşlem başarılı");
        }
        [HttpGet("ChangeMenuTabletatusToFalse/{id}")]
        public IActionResult ChangeMenuTabletatusToFalse(int id)
        {
            _MenuTableervice.TChangeMenuTableStatusToFalse(id);
            return Ok("İşlem başarılı");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMenuTable(int id)
        {
            _MenuTableervice.TDelete(_MenuTableervice.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateMenuTable(CreateMenuTableDto dto)
        {
            _MenuTableervice.TAdd(_mapper.Map<MenuTable>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateMenuTable(ResultMenuTableDto dto)
        {
            _MenuTableervice.TUpdate(_mapper.Map<MenuTable>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
