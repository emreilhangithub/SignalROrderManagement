using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.DiscountDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IDiscountService _discountService;
        private readonly IMapper _mapper;
        public DiscountController(IDiscountService discountService, IMapper mapper)
        {
            _discountService = discountService;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult DiscountList()
        {
            var value = _mapper.Map<List<ResultDiscountDto>>(_discountService.TGetListAll());
            return Ok(value);
        }
        [HttpPost]
        public IActionResult CreateDiscount(CreateDiscountDto createDiscountDto)
        {
            var value = _mapper.Map<Discount>(createDiscountDto);
            _discountService.TAdd(value);
            return Ok("İndirim Bilgisi Eklendi");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteDiscount(int id)
        {
            var value = _discountService.TGetByID(id);
            _discountService.TDelete(value);
            return Ok("İndirim Bilgisi Silindi");
        }
        [HttpGet("{id}")]
        public IActionResult GetDiscount(int id)
        {
            var value = _discountService.TGetByID(id);
            if (value == null) return NotFound();
            return Ok(new GetDiscountDto
            {
                DiscountID = value.DiscountID,
                Title = value.Title,
                Description = value.Description,
                ImageUrl = value.ImageUrl,
                Status = value.Status,
                Code = value.Code,
                DiscountType = value.DiscountType,
                CouponAmount = value.CouponAmount,
                StartDate = value.StartDate,
                EndDate = value.EndDate,
                MinimumCartAmount = value.MinimumCartAmount,
                UsageLimit = value.UsageLimit,
                ProductID = value.ProductID,
                CategoryID = value.CategoryID
            });
        }
        [HttpPut]
        public IActionResult UpdateDiscount(UpdateDiscountDto updateDiscountDto)
        {
            var value = _discountService.TGetByID(updateDiscountDto.DiscountID);
            if (value == null) return NotFound();
            value.Title = updateDiscountDto.Title;
            value.Description = updateDiscountDto.Description;
            value.ImageUrl = updateDiscountDto.ImageUrl;
            value.Status = updateDiscountDto.Status;
            value.Code = updateDiscountDto.Code;
            value.DiscountType = updateDiscountDto.DiscountType;
            value.CouponAmount = updateDiscountDto.CouponAmount;
            value.MinimumCartAmount = updateDiscountDto.MinimumCartAmount;
            value.StartDate = updateDiscountDto.StartDate;
            value.EndDate = updateDiscountDto.EndDate;
            value.UsageLimit = updateDiscountDto.UsageLimit;
            value.ProductID = updateDiscountDto.ProductID;
            value.CategoryID = updateDiscountDto.CategoryID;
            _discountService.TUpdate(value);
            return Ok("İndirim Bilgisi Güncellendi");
        }
        [HttpGet("ChangeStatusToTrue/{id}")]
        public IActionResult ChangeStatusToTrue(int id)
        {
            _discountService.TChangeStatusToTrue(id);
            return Ok("Ürün İndirimi Aktif Hale Getirildi");
        }

        [HttpGet("ChangeStatusToFalse/{id}")]
        public IActionResult ChangeStatusToFalse(int id)
        {
            _discountService.TChangeStatusToFalse(id);
            return Ok("Ürün İndirimi Pasif Hale Getirildi");
        }

        [HttpGet("GetListByStatusTrue")]
        public IActionResult GetListByStatusTrue()
        {
            return Ok(_discountService.TGetListByStatusTrue());
        }
    }
}
