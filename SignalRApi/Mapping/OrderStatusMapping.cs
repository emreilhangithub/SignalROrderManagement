using AutoMapper;
using SignalR.DtoLayer.OrderStatusDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Mapping
{
    public class OrderStatusMapping : Profile
    {
        public OrderStatusMapping()
        {
            CreateMap<OrderStatus, ResultOrderStatusDto>();
        }
    }
}
