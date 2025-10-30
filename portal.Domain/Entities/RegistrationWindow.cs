using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace portal.Domain.Entities
{
    public class RegistrationWindow
    {
        public int Id { get; set; }                 
        public DateTime StartUtc { get; set; }      
        public DateTime EndUtc { get; set; }

        public bool IsOpenInEgypt()
        {
           
            var egyptZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
            var nowEgypt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, egyptZone);

           
            var startEgypt = TimeZoneInfo.ConvertTimeFromUtc(StartUtc, egyptZone);
            var endEgypt = TimeZoneInfo.ConvertTimeFromUtc(EndUtc, egyptZone);

            
            return nowEgypt >= startEgypt && nowEgypt <= endEgypt;
        }
    }
}
