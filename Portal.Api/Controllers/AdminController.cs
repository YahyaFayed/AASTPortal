using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portal.Api.Data;

namespace Portal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly PortalDbContext _context;

        public AdminController(PortalDbContext context)
        {
            _context = context;
        }

        [HttpGet("registrations")]
        public async Task<IActionResult> GetAllRegistrations()
        {
            var registrations = await _context.RegistrationForms
                .Include(f => f.Student)
                .Include(f => f.Lines)
                    .ThenInclude(l => l.ClassOffering)
                        .ThenInclude(o => o.Course)
                .Include(f => f.Lines)
                    .ThenInclude(l => l.ClassOffering.Lecturer)
                .Where(f => f.IsSubmitted)
                .Select(f => new
                {
                    FormId = f.Id,
                    StudentId = f.Student.RegNum,
                    StudentCollege = f.Student.College,
                    StudentDept = f.Student.Department,
                    SubmittedAt = f.SubmittedAt,
                    Courses = f.Lines.Select(l => new
                    {
                        l.ClassOffering.Course.Title,
                        Lecturer = l.ClassOffering.Lecturer.Name,
                        l.ClassOffering.Day,
                        l.ClassOffering.TimeSlot
                    })
                })
                .ToListAsync();

            return Ok(registrations);
        }

        [HttpDelete("registration/{formId}")]
        public async Task<IActionResult> DeleteRegistration(int formId)
        {
            var form = await _context.RegistrationForms
                .Include(f => f.Lines)
                .FirstOrDefaultAsync(f => f.Id == formId);

            if (form == null)
                return NotFound("Registration form not found.");

            _context.RegistrationLines.RemoveRange(form.Lines);
            _context.RegistrationForms.Remove(form);
            await _context.SaveChangesAsync();

            return Ok("Registration deleted successfully.");
        }
    }
}
