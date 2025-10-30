using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portal.Domain.Entities;
using Portal.Api.Data;

namespace Portal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassOfferingController : ControllerBase
    {
        private readonly PortalDbContext _context;
        public ClassOfferingController(PortalDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClassOffering>>> GetOfferings()
        {
            return await _context.ClassOfferings
                .Include(o => o.Course)
                .Include(o => o.TimeSlot)
                .Include(o => o.Lecturer)
                .ToListAsync();
        }

       
        [HttpGet("by-course/{courseId}")]
        public async Task<ActionResult<IEnumerable<ClassOffering>>> GetByCourse(int courseId)
        {
            return await _context.ClassOfferings
                .Where(o => o.Course.Id == courseId)
                .Include(o => o.Lecturer)
                .Include(o => o.TimeSlot)
                .ToListAsync();
        }

       
       
    }

}
