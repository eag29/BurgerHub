using AutoMapper;
using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.EntityLayer.Entities;

namespace Eag.BurgerHub.Api.Mapping
{
    public class MessageMapping:Profile
    {
        public MessageMapping()
        {
            CreateMap<Message, ResultMessageDto>().ReverseMap();
            CreateMap<Message, CreateMessageDto>().ReverseMap();
        }
    }
}
