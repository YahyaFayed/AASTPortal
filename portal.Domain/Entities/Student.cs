using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace portal.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }                     
        public int RegNum { get; set; }
        public string PasswordHash { get; set; } = default!;
        public string College { get; set; } = default!;
        public string Department { get; set; } = default!;
        public ICollection<RegistrationForm> Registrations { get; set; } = new List<RegistrationForm>();
    }
}

