using Microsoft.AspNetCore.Mvc;
using ErSolutionBD.Application.DTOs;
using ErSolutionBD.Application.Interfaces.Services;

namespace ErSolutionBD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstrumentsController : ControllerBase
    {
        private readonly IInstrumentService _instrumentService;

        public InstrumentsController(IInstrumentService instrumentService)
        {
            _instrumentService = instrumentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var instruments = await _instrumentService.GetAllInstrumentsAsync();
            return Ok(instruments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var instrument = await _instrumentService.GetInstrumentByIdAsync(id);
            if (instrument == null)
                return NotFound();
            return Ok(instrument);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var instruments = await _instrumentService.GetInstrumentsByCategoryAsync(categoryId);
            return Ok(instruments);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest("Search term cannot be empty");

            var instruments = await _instrumentService.SearchInstrumentsAsync(term);
            return Ok(instruments);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInstrumentDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var instrument = await _instrumentService.CreateInstrumentAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = instrument.Id }, instrument);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateInstrumentDto updateDto)
        {
            if (id != updateDto.Id)
                return BadRequest("ID mismatch");

            var instrument = await _instrumentService.UpdateInstrumentAsync(updateDto);
            return Ok(instrument);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _instrumentService.DeleteInstrumentAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}