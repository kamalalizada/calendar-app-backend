using Business.Abstract;
using Entity.Concrete;
using Entity.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CalendarApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EntryController : ControllerBase
    {
        private readonly IEntryService _service;

        public EntryController(IEntryService service)
        {
            _service = service;
        }

   
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var entries = await _service.GetAllAsync();

            var dtoList = entries.Select(e => new EntryDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Type = e.Type,
                Note = e.Note,
                Date = e.Date,
                CategoryIds = e.EntryCategories.Select(ec => ec.CategoryId).ToArray()
            }).ToList();

            return Ok(dtoList);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entry = await _service.GetByIdAsync(id);
            if (entry == null) return NotFound();

            var dto = new EntryDto
            {
                Id = entry.Id,
                Amount = entry.Amount,
                Type = entry.Type,
                Note = entry.Note,
                Date = entry.Date,
                CategoryIds = entry.EntryCategories.Select(ec => ec.CategoryId).ToArray()
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] EntryDto dto)
        {
            if (dto == null || dto.CategoryIds.Length == 0)
                return BadRequest("Invalid data or missing categories");

            var entry = new Entry
            {
                Amount = dto.Amount,
                Type = dto.Type,
                Note = dto.Note ?? "",
                Date = dto.Date,
                EntryCategories = dto.CategoryIds.Select(cid => new EntryCategory
                {
                    CategoryId = cid
                }).ToList()
            };

            await _service.AddAsync(entry);

            dto.Id = entry.Id;
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] EntryDto dto)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Amount = dto.Amount;
            existing.Type = dto.Type;
            existing.Note = dto.Note;
            existing.Date = dto.Date;

            existing.EntryCategories = dto.CategoryIds.Select(cid => new EntryCategory
            {
                EntryId = existing.Id,
                CategoryId = cid
            }).ToList();

            await _service.UpdateAsync(existing);
            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok();
        }

        [HttpGet("get-by-month/{year}/{month}")]
        public async Task<IActionResult> GetByMonth(int year, int month)
        {
            var entries = await _service.GetByMonthAsync(year, month);

            var dtoList = entries.Select(e => new EntryDto
            {
                Id = e.Id,
                Amount = e.Amount,
                Type = e.Type,
                Note = e.Note,
                Date = e.Date,
                CategoryIds = e.EntryCategories.Select(ec => ec.CategoryId).ToArray()
            }).ToList();

            return Ok(dtoList);
        }
    }
}
