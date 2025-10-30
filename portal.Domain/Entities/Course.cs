namespace portal.Domain.Entities
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseCode { get; set; } = default!;
        public string Title { get; set; } = default!;
        public int CreditHours  { get; set; } = default!;
        public ICollection<ClassOffering> ClassOfferings { get; set; } = new List<ClassOffering>();
    }
}