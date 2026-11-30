using AutoMapper;
using SignalR.DtoLayer.OrderDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Mapping
{
    public class OrderMapping : Profile
    {
        public OrderMapping()
        {
            CreateMap<Order, ResultOrderDto>()
                .ForMember(dto => dto.OrderStatusName, options => options.MapFrom(order =>
                    order.OrderStatus == null ? string.Empty : order.OrderStatus.Name))
                .ForMember(dto => dto.MenuTableName, options => options.MapFrom(order =>
                    order.MenuTable == null ? string.Empty : order.MenuTable.Name));
            CreateMap<Order, CreateOrderDto>().ReverseMap()
                .ForMember(order => order.OrderStatus, options => options.Ignore());
            CreateMap<Order, GetOrderDto>()
                .ForMember(dto => dto.OrderStatusName, options => options.MapFrom(order =>
                    order.OrderStatus == null ? string.Empty : order.OrderStatus.Name))
                .ForMember(dto => dto.MenuTableName, options => options.MapFrom(order =>
                    order.MenuTable == null ? string.Empty : order.MenuTable.Name));
            CreateMap<Order, UpdateOrderDto>().ReverseMap()
                .ForMember(order => order.OrderStatus, options => options.Ignore())
                .ForMember(order => order.OrderStatusID, options => options.Condition(dto => dto.OrderStatusID.HasValue));
        }
    }
}
