namespace CartMicroServiceApiNet.Application.DTOs
{
    public class CartDTO
    {
        public int Id { get; set; }
        public string UserEmail { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public bool Enabled { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
    }
}
