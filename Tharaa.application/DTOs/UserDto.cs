namespace Tharaa.Application.DTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }          // معرف المستخدم
        public string Username { get; set; }  // اسم المستخدم
        public string Email { get; set; }     // البريد الإلكتروني
        public string Role { get; set; }      // الدور (Admin, Customer)
    }
}
