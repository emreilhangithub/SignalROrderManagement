using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.OrderDetailDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailController : ControllerBase
    {
        private readonly IOrderDetailService _orderDetailService;
        private readonly IMapper _mapper;

        public OrderDetailController(IOrderDetailService orderDetailService, IMapper mapper)
        {
            _orderDetailService = orderDetailService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult OrderDetailList()
        {
            var values = _mapper.Map<List<ResultOrderDetailDto>>(_orderDetailService.TGetOrderDetailsWithProduct());
            return Ok(values);
        }

        [HttpGet("ByOrder/{orderId}")]
        public IActionResult GetOrderDetailsByOrderID(int orderId)
        {
            var values = _orderDetailService.TGetOrderDetailsByOrderID(orderId);
            return Ok(_mapper.Map<List<ResultOrderDetailDto>>(values));
        }

        [HttpPost]
        public IActionResult CreateOrderDetail(CreateOrderDetailDto createOrderDetailDto)
        {
            var value = _mapper.Map<OrderDetail>(createOrderDetailDto);
            _orderDetailService.TAdd(value);
            return Ok("Sipariş detayı eklendi");
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrderDetail(int id)
        {
            var value = _orderDetailService.TGetByID(id);
            if (value == null)
            {
                return NotFound();
            }

            _orderDetailService.TDelete(value);
            return Ok("Sipariş detayı silindi");
        }

        [HttpPut]
        public IActionResult UpdateOrderDetail(UpdateOrderDetailDto updateOrderDetailDto)
        {
            var existingOrderDetail = _orderDetailService.TGetByID(updateOrderDetailDto.OrderDetailID);
            if (existingOrderDetail == null)
            {
                return NotFound();
            }

            var value = _mapper.Map(updateOrderDetailDto, existingOrderDetail);
            _orderDetailService.TUpdate(value);
            return Ok("Sipariş detayı güncellendi");
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderDetail(int id)
        {
            var value = _orderDetailService.TGetByID(id);
            if (value == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<GetOrderDetailDto>(value));
        }
    }
}
