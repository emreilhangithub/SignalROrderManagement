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
        private readonly IMenuTableService _menuTableService;
        private readonly IMapper _mapper;

        public OrdersController(IOrderService orderService, IOrderStatusService orderStatusService, IMenuTableService menuTableService, IMapper mapper)
        {
            _orderService = orderService;
            _orderStatusService = orderStatusService;
            _menuTableService = menuTableService;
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

            var table = createOrderDto.MenuTableID > 0
                ? _menuTableService.TGetByID(createOrderDto.MenuTableID)
                : null;
            if (table == null)
            {
                return BadRequest("Seçilen masa bulunamadı.");
            }

            if (IsActiveStatus(createOrderDto.OrderStatusID) && table.Status)
            {
                return Conflict("Bu masa dolu. Önce mevcut masa hesabını kapatın veya siparişi iptal edin.");
            }

            var value = _mapper.Map<Order>(createOrderDto);
            _orderService.TAdd(value);

            if (IsActiveStatus(value.OrderStatusID))
            {
                _menuTableService.TChangeMenuTableStatusToTrue(table.MenuTableID);
            }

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

            var table = value.MenuTableID > 0 ? _menuTableService.TGetByID(value.MenuTableID) : null;
            _orderService.TDelete(value);

            if (table != null && !HasAnotherActiveOrder(value.MenuTableID, value.OrderID))
            {
                _menuTableService.TChangeMenuTableStatusToFalse(table.MenuTableID);
            }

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

            var targetTable = updateOrderDto.MenuTableID > 0
                ? _menuTableService.TGetByID(updateOrderDto.MenuTableID)
                : null;
            if (targetTable == null)
            {
                return BadRequest("Seçilen masa bulunamadı.");
            }

            var tableChanged = existingOrder.MenuTableID != updateOrderDto.MenuTableID;
            if (tableChanged && IsActiveStatus(updateOrderDto.OrderStatusID) && targetTable.Status)
            {
                return Conflict("Seçilen masa dolu. Lütfen boş bir masa seçin.");
            }

            var value = _mapper.Map(updateOrderDto, existingOrder);
            _orderService.TUpdate(value);

            if (IsActiveStatus(value.OrderStatusID))
            {
                _menuTableService.TChangeMenuTableStatusToTrue(targetTable.MenuTableID);
            }
            else if (IsFinalStatus(value.OrderStatusID) && !HasAnotherActiveOrder(value.MenuTableID, value.OrderID))
            {
                _menuTableService.TChangeMenuTableStatusToFalse(targetTable.MenuTableID);
            }

            return Ok("Sipariş güncellendi");
        }

        private bool HasAnotherActiveOrder(int menuTableId, int excludedOrderId)
        {
            return _orderService.TGetListAll().Any(order =>
                order.OrderID != excludedOrderId &&
                order.MenuTableID == menuTableId &&
                IsActiveStatus(order.OrderStatusID));
        }

        private static bool IsActiveStatus(int? statusId) => statusId is 1 or 2 or 3;

        private static bool IsFinalStatus(int? statusId) => statusId is 4 or 5;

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
