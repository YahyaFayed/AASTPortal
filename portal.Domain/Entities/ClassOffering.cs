using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace portal.Domain.Entities
{
    public class ClassOffering
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }

        [ForeignKey("Lecturer")]
        public int LecturerId { get; set; }
        
        public Lecturer? Lecturer { get; set; }

        public string? Day { get; set; }
        public string? TimeSlot { get; set; }

       
        public int Capacity { get; set; } = 30;

        
        public ICollection<RegistrationLine> Lines { get; set; } = new List<RegistrationLine>();
    }
}
