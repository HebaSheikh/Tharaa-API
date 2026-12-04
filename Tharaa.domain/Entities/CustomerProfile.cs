namespace Tharaa.Domain.Entities
{
    public class CustomerProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumberEncrypted { get; set; }
        public string AddressEncrypted { get; set; }
    }
}
