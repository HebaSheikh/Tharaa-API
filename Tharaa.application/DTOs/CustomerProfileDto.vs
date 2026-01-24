namespace Tharaa.Application.DTOs
{
    public class CustomerProfileDto
    {
        public Guid UserId { get; set; }          // معرف المستخدم
        public string FullName { get; set; }      // الاسم الكامل
        public string PhoneNumber { get; set; }   // رقم الهاتف
        public string Address { get; set; }       // العنوان
    }
}
