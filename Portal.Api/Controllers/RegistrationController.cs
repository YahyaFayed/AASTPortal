using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portal.Domain.Entities;
using Portal.Api.Data;

namespace Portal.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student,Admin")]
    public class RegistrationController : ControllerBase
    {
        private readonly PortalDbContext _context;

        public RegistrationController(PortalDbContext context)
        {
            _context = context;
        }

        [HttpGet("available/{studentId}")]
        public async Task<IActionResult> GetAvailableCourses(long studentId)
        {
            var offerings = await _context.ClassOfferings
                .Include(c => c.Course)
                .Include(c => c.Lecturer)
                .Select(c => new
                {
                    Id = c.Id,
                    CourseTitle = c.Course.Title,
                    LecturerName = c.Lecturer.Name,
                    Day = c.Day,
                    TimeSlot = c.TimeSlot,
                    CreditHours = c.Course.CreditHours,
                    Capacity = c.Capacity
                })
                .ToListAsync();

            return Ok(offerings);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddCourse([FromBody] AddCourseRequest request)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.RegNum == request.StudentId);
            if (student == null)
                return NotFound("Student not found.");

            var offering = await _context.ClassOfferings
                .Include(o => o.Course)
                .Include(o => o.Lecturer)
                .FirstOrDefaultAsync(o => o.Id == request.ClassOfferingId);
            if (offering == null)
                return NotFound("Course offering not found.");

            var form = await _context.RegistrationForms
                .Include(f => f.Lines)
                .ThenInclude(l => l.ClassOffering)
                .ThenInclude(c => c.Course)
                .FirstOrDefaultAsync(f => f.StudentId == student.Id && !f.IsSubmitted);

            if (form == null)
            {
                form = new RegistrationForm
                {
                    StudentId = student.Id,
                    CreatedAt = DateTime.UtcNow,
                    IsSubmitted = false,
                    Lines = new List<RegistrationLine>()
                };
                _context.RegistrationForms.Add(form);
            }

            if (form.Lines.Any(l => l.ClassOfferingId == offering.Id))
                return BadRequest("You have already added this course.");

            if (form.Lines.Any(l => l.ClassOffering.Day == offering.Day && l.ClassOffering.TimeSlot == offering.TimeSlot))
                return BadRequest("Time conflict detected.");

            int currentCredits = form.Lines.Sum(l => l.ClassOffering.Course.CreditHours);
            if (currentCredits + offering.Course.CreditHours > 18)
                return BadRequest("You cannot exceed 18 credit hours.");

            int enrolledCount = await _context.RegistrationLines.CountAsync(l => l.ClassOfferingId == offering.Id);
            if (enrolledCount >= offering.Capacity)
                return BadRequest("This class is full.");

            form.Lines.Add(new RegistrationLine { ClassOfferingId = offering.Id });
            await _context.SaveChangesAsync();

            return Ok($"Added {offering.Course.Title} successfully.");
        }

        [HttpDelete("remove/{studentId}/{offeringId}")]
        public async Task<IActionResult> RemoveCourse(long studentId, int offeringId)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.RegNum == studentId);
            if (student == null)
                return NotFound("Student not found.");

            var form = await _context.RegistrationForms
                .Include(f => f.Lines)
                .FirstOrDefaultAsync(f => f.StudentId == student.Id && !f.IsSubmitted);

            if (form == null)
                return NotFound("No active registration found.");

            var line = form.Lines.FirstOrDefault(l => l.ClassOfferingId == offeringId);
            if (line == null)
                return NotFound("Course not found in your temporary registration.");

            _context.RegistrationLines.Remove(line);
            await _context.SaveChangesAsync();

            return Ok("Course removed successfully.");
        }

        [HttpPost("submit/{studentId}")]
        public async Task<IActionResult> SubmitRegistration(long studentId)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.RegNum == studentId);
            if (student == null)
                return NotFound("Student not found.");

            var form = await _context.RegistrationForms
                .Include(f => f.Lines)
                .FirstOrDefaultAsync(f => f.StudentId == student.Id && !f.IsSubmitted);

            if (form == null)
                return BadRequest("No active registration form found.");

            form.IsSubmitted = true;
            form.SubmittedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok("Registration submitted successfully.");
        }

        [HttpGet("schedule/{studentId}")]
        public async Task<IActionResult> GetSchedule(long studentId)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.RegNum == studentId);
            if (student == null)
                return NotFound("Student not found.");

            var form = await _context.RegistrationForms
                .Include(f => f.Lines)
                    .ThenInclude(l => l.ClassOffering)
                        .ThenInclude(c => c.Course)
                .Include(f => f.Lines)
                    .ThenInclude(l => l.ClassOffering.Lecturer)
                .Where(f => f.StudentId == student.Id && f.IsSubmitted)
                .OrderByDescending(f => f.SubmittedAt)
                .FirstOrDefaultAsync();

            if (form == null)
                return NotFound("No submitted schedule found.");

            var schedule = form.Lines.Select(l => new
            {
                CourseTitle = l.ClassOffering.Course.Title,
                LecturerName = l.ClassOffering.Lecturer.Name,
                Day = l.ClassOffering.Day,
                TimeSlot = l.ClassOffering.TimeSlot
            });

            return Ok(schedule);
        }
    }

    public class AddCourseRequest
    {
        public long StudentId { get; set; }
        public int ClassOfferingId { get; set; }
    }
}
