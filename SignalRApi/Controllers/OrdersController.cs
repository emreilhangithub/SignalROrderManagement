using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.OrderDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IOrderStatusService _orderStatusService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IOrderStatusService orderStatusService, IMapper mapper)
        {
            _orderService = orderService;
            _orderStatusService = orderStatusService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult OrderList()
        {
            var values = _mapper.Map<List<ResultOrderDto>>(_orderService.TGetOrdersWithStatus());
            return Ok(values);
        }

        [HttpPost]
        public IActionResult CreateOrder(CreateOrderDto createOrderDto)
        {
            if (!createOrderDto.OrderStatusID.HasValue ||
                _orderStatusService.TGetByID(createOrderDto.OrderStatusID.Value) == null)
            {
                return BadRequest("Geçersiz sipariş durumu.");
            }

            var value = _mapper.Map<Order>(createOrderDto);
            _orderService.TAdd(value);
            return Ok(value.OrderID);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var value = _orderService.TGetOrderWithStatusByID(id);
            if (value == null)
            {
                return NotFound();
            }

            _orderService.TDelete(value);
            return Ok("Sipariş silindi");
        }

        [HttpPut]
        public IActionResult UpdateOrder(UpdateOrderDto updateOrderDto)
        {
            if (updateOrderDto.OrderStatusID.HasValue &&
                _orderStatusService.TGetByID(updateOrderDto.OrderStatusID.Value) == null)
            {
                return BadRequest("Geçersiz sipariş durumu.");
            }

            var existingOrder = _orderService.TGetByID(updateOrderDto.OrderID);
            if (existingOrder == null)
            {
                return NotFound();
            }

            var value = _mapper.Map(updateOrderDto, existingOrder);
            _orderService.TUpdate(value);
            return Ok("Sipariş güncellendi");
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var value = _orderService.TGetOrderWithStatusByID(id);
            if (value == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<GetOrderDto>(value));
        }

        [HttpGet("TotalOrderCount")]
        public IActionResult TotalOrderCount()
        {
            return Ok(_orderService.TTotalOrderCount());
        }

        [HttpGet("ActiveOrderCount")]
        public IActionResult ActiveOrderCount()
        {
            return Ok(_orderService.TActiveOrderCount());
        }

        [HttpGet("LastOrderPrice")]
        public IActionResult LastOrderPrice()
        {
            return Ok(_orderService.TLastOrderPrice());
        }
    }
}
