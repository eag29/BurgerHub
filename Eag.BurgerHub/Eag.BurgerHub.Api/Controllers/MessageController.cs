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
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IMapper _mapper;

        public MessageController(IMessageService messageService, IMapper mapper)
        {
            _messageService = messageService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult MessageList()
        {
            return Ok(_mapper.Map<List<ResultMessageDto>>(_messageService.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdMessage(int id)
        {
            return Ok(_mapper.Map<ResultMessageDto>(_messageService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMessage(int id)
        {
            _messageService.TDelete(_messageService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateMessage(CreateMessageDto dto)
        {
            _messageService.TAdd(_mapper.Map<Message>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateMessage(ResultMessageDto dto)
        {
            _messageService.TUpdate(_mapper.Map<Message>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
