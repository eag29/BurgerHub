using AutoMapper;
using Eag.BurgerHub.BusinessLayer.Abstract;
using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.EntityLayer.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateBookingDto> _validator;

        public BookingController(IBookingService bookingService, IMapper mapper, IValidator<CreateBookingDto> validator)
        {
            _bookingService = bookingService;
            _mapper = mapper;
            _validator = validator;
        }
        [HttpGet]
        public IActionResult BookingList()
        {
            return Ok(_mapper.Map<List<ResultBookingDto>>(_bookingService.TGetAll()));
        }
        [HttpGet("{id}")]
        public IActionResult GetByIdBooking(int id)
        {
            return Ok(_mapper.Map<ResultBookingDto>(_bookingService.TGetById(id)));
        }
        [HttpGet("BookingStatusAproved")]
        public IActionResult BookingStatusAproved(int id)
        {
            _bookingService.TBookingStatusApproved(id);
            return Ok("Rezervasyon açıklaması değiştirildi");
        }
        [HttpGet("BookingStatusCanceled")]
        public IActionResult BookingStatusCanceled(int id)
        {
            _bookingService.TBookingStatusCanceled(id);
            return Ok("Rezervasyon açıklaması değiştirildi");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(int id)
        {
            _bookingService.TDelete(_bookingService.TGetById(id));
            return Ok("Silme işlemi başarılı");
        }
        [HttpPost]
        public IActionResult CreateBooking([FromBody] CreateBookingDto dto)
        {
            var validationResult = _validator.Validate(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }
            var values = _mapper.Map<Booking>(dto);
            _bookingService.TAdd(values);
            return Ok("Ekleme işlemi başarılı");
        }
        [HttpPut]
        public IActionResult UpdateBooking(ResultBookingDto dto)
        {
            _bookingService.TUpdate(_mapper.Map<Booking>(dto));
            return Ok("Güncelleme işlemi başarılı");
        }
    }
}
