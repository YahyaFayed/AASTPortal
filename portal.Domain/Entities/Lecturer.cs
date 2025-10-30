using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace portal.Domain.Entities
{
    public class Lecturer
    {
        public int Id { get; set; }                        
        public string Name { get; set; } = default!;       
        public string Department { get; set; } = default!;
        public ICollection<ClassOffering> ClassOfferings { get; set; } = new List<ClassOffering>();
    }
}
