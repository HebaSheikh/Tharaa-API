namespace Tharaa.Application.DTOs
{
    public class PaymentDto
    {
        public Guid OrderId { get; set; }         // معرف الطلب
        public decimal Amount { get; set; }       // المبلغ
        public string Token { get; set; }         // رمز الدفع
        public string Status { get; set; }        // الحالة (Pending, Completed, Failed)
    }
}
