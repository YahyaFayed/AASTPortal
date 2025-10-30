namespace portal.Domain.Entities
{
    public class RegistrationLine
    {
        public int Id { get; set; }                    
        public int RegistrationFormId { get; set; }
        public RegistrationForm RegistrationForm { get; set; } = default!;
        public int ClassOfferingId { get; set; }
        public ClassOffering ClassOffering { get; set; } = default!;
    }
}
