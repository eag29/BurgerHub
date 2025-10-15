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
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public NotificationController(INotificationService notificationService, IMapper mapper)
        {
            _notificationService = notificationService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult NotificationList()
        {
            return Ok(_mapper.Map<List<ResultNotificationDto>>(_notificationService.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdNotification(int id)
        {
            return Ok(_mapper.Map<ResultNotificationDto>(_notificationService.TGetById(id)));
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteNotification(int id)
        {
            _notificationService.TDelete(_notificationService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateNotification(CreateNotificationDto dto)
        {
            dto.Status = true;
            _notificationService.TAdd(_mapper.Map<Notification>(dto));
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateNotification(ResultNotificationDto dto)
        {
            _notificationService.TUpdate(_mapper.Map<Notification>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
        [HttpGet("NotificationCountByStatusFalse")]
        public IActionResult NotificationCountByStatusFalse()
        {
            return Ok(_notificationService.TNotificationCountByStatusFalse());
        }
        [HttpGet("NotificationStatusChangeToTrue/{id}")]
        public IActionResult NotificationStatusChangeToTrue(int id)
        {
            _notificationService.TNotificationStatusChangeToTrue(id);
            return Ok("İşlem başarılı");
        }
        [HttpGet("NotificationStatusChangeToFalse/{id}")]
        public IActionResult NotificationStatusChangeToFalse(int id)
        {
            _notificationService.TNotificationStatusChangeToFalse(id);
            return Ok("İşlem başarılı");
        }
    }
}
