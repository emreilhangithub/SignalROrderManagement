using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SignalR.BusinessLayer.Abstract;
using SignalR.DtoLayer.MenuTableDto;
using SignalR.EntityLayer.Entities;

namespace SignalRApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuTablesController : ControllerBase
    {
        private readonly IMenuTableService _menuTableService;
        private readonly IMapper _mapper;
        public MenuTablesController(IMenuTableService menuTableService, IMapper mapper)
        {
            _menuTableService = menuTableService;
            _mapper = mapper;
        }
        [HttpGet("MenuTableCount")]
        public IActionResult MenuTableCount()
        {
            return Ok(_menuTableService.TMenuTableCount());
        }
        [HttpGet]
        public IActionResult MenuTableList()
        {
            var values = _menuTableService.TGetListAll();
            return Ok(_mapper.Map<List<ResultMenuTableDto>>(values));
        }
        [HttpPost]
        public IActionResult CreateMenuTable(CreateMenuTableDto createMenuTableDto)
        {
            createMenuTableDto.Status = false;
            // QR kodu masa kaydından hemen sonra üretileceği için ilk kayıtta boş yol kullanılır.
            createMenuTableDto.ImageUrl ??= string.Empty;
            var value = _mapper.Map<MenuTable>(createMenuTableDto);
            _menuTableService.TAdd(value);
            return Ok(value.MenuTableID);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteMenuTable(int id)
        {
            var value = _menuTableService.TGetByID(id);
            _menuTableService.TDelete(value);
            return Ok("Masa Silindi");
        }
        [HttpPut]
        public IActionResult UpdateMenuTable(UpdateMenuTableDto updateMenuTableDto)
        {
            var value = _menuTableService.TGetByID(updateMenuTableDto.MenuTableID);
            if (value == null) return NotFound();
            value.Name = updateMenuTableDto.Name;
            value.Status = updateMenuTableDto.Status;
            value.ImageUrl = updateMenuTableDto.ImageUrl;
            _menuTableService.TUpdate(value);
            return Ok("Masa Bilgisi Güncellendi");
        }
        [HttpGet("{id}")]
        public IActionResult GetMenuTable(int id)
        {
            var value = _menuTableService.TGetByID(id);
            if (value == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<GetMenuTableDto>(value));
        }

        [HttpPost("{id}/occupy")]
        public IActionResult OccupyMenuTable(int id)
        {
            if (_menuTableService.TTryOccupyMenuTable(id))
            {
                return NoContent();
            }

            return _menuTableService.TGetByID(id) == null
                ? NotFound("Masa bulunamadı.")
                : Conflict("Bu masa başka bir müşteri tarafından seçilmiş.");
        }

        [HttpPost("{id}/release")]
        public IActionResult ReleaseMenuTable(int id)
        {
            if (_menuTableService.TGetByID(id) == null)
            {
                return NotFound("Masa bulunamadı.");
            }

            _menuTableService.TChangeMenuTableStatusToFalse(id);
            return NoContent();
        }

        [HttpGet("ChangeMenuTableStatusToTrue")]
        public IActionResult ChangeMenuTableStatusToTrue(int id)
        {
            _menuTableService.TChangeMenuTableStatusToTrue(id);
            return Ok("İşlem başarılı");
        }

        [HttpGet("ChangeMenuTableStatusToFalse")]
        public IActionResult ChangeMenuTableStatusToFalse(int id)
        {
            _menuTableService.TChangeMenuTableStatusToFalse(id);
            return Ok("İşlem başarılı");
        }
    }
}
