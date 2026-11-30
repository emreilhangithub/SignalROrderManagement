using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.OrderStatusDto;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusesController : ControllerBase
    {
        private readonly IOrderStatusService _orderStatusService;
        private readonly IMapper _mapper;

        public OrderStatusesController(IOrderStatusService orderStatusService, IMapper mapper)
        {
            _orderStatusService = orderStatusService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult OrderStatusList()
        {
            var values = _mapper.Map<List<ResultOrderStatusDto>>(_orderStatusService.TGetOrderStatuses());
            return Ok(values);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderStatus(int id)
        {
            var value = _orderStatusService.TGetByID(id);
            if (value == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<ResultOrderStatusDto>(value));
        }
    }
}
