namespace portal.Domain.Entities
{
    public class TimeSlot
    {
        public int Id { get; set; }                    
        public int ClassOfferingId { get; set; }
        public ClassOffering ClassOffering { get; set; } = default!;
        public DayOfWeek Day { get; set; }
        public int SlotNumber { get; set; }
        
    }
}