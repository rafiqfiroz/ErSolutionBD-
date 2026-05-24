using Microsoft.AspNetCore.Mvc;
using ErSolutionBD.Application.Interfaces.Services;

namespace ErSolutionBD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public DashboardController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Get dashboard statistics
        /// </summary>
        [HttpGet("stats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetStats()
        {
            var stats = await _categoryService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}