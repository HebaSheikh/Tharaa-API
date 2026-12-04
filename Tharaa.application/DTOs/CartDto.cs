namespace Tharaa.Application.DTOs
{
    public class CartDto
    {
        public Guid UserId { get; set; }              // معرف المستخدم
        public List<CartItemDto> Items { get; set; }  // عناصر السلة
    }

    public class CartItemDto
    {
        public Guid UserId { get; set; }              // معرف المستخدم
        public Guid ProductId { get; set; }           // معرف المنتج
        public int Quantity { get; set; }             // الكمية
    }
}
