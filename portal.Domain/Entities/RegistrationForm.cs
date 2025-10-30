using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace portal.Domain.Entities
{
    public class RegistrationForm
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  
        public DateTime? SubmittedAt { get; set; }                  
        public bool IsSubmitted { get; set; } = false;             
        public ICollection<RegistrationLine> Lines { get; set; } = new List<RegistrationLine>();
    }
}
