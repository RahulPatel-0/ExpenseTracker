using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpenseTrackerAPI.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public abstract class ApiBaseController : ControllerBase
    {
        protected int CurrentUserId
        {
            get
            {
                var claims = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("nameid")
                    ?? User.FindFirstValue("sub");
                return int.TryParse(claims, out var id) ? id : throw new UnauthorizedAccessException
                    ("user Id claim is missing or invalid");
            }
        }
    }
}
