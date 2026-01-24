namespace Tharaa.Application.DTOs
{
    public class OrderDto
    {
        public Guid Id { get; set; }              // معرف الطلب
        public Guid CustomerId { get; set; }      // معرف العميل
        public DateTime OrderDate { get; set; }   // تاريخ الطلب
        public decimal TotalAmount { get; set; }  // المجموع الكلي
        public List<OrderItemDto> Items { get; set; } // عناصر الطلب
    }

    public class OrderItemDto
    {
        public Guid ProductId { get; set; }       // معرف المنتج
        public int Quantity { get; set; }         // الكمية
        public decimal UnitPrice { get; set; }    // سعر الوحدة
    }
}
