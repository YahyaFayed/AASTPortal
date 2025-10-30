using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portal.Domain.Entities;
using Portal.Api.Data;

namespace Portal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationWindowController : ControllerBase
    {
        private readonly PortalDbContext _context;
        public RegistrationWindowController(PortalDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<RegistrationWindow>> GetWindow()
        {
            var window = await _context.RegistrationWindows.FirstOrDefaultAsync();
            return window ?? new RegistrationWindow();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SetWindow(RegistrationWindow w)
        {
            var current = await _context.RegistrationWindows.FirstOrDefaultAsync();
            if (current == null)
            {
                _context.RegistrationWindows.Add(w);
            }
            else
            {
                current.StartUtc = w.StartUtc;
                current.EndUtc = w.EndUtc;
            }
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
