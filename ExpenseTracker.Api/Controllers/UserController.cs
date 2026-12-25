using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IAuthService authService) : ApiBaseController
    {
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var result = await authService.GetCurrentUserAsync(CurrentUserId);
            if (result.StatusCode != 200)
            {
                return StatusCode(result.StatusCode, result.Message);
            }
            return Ok(result.Data);
        }
    }
}
