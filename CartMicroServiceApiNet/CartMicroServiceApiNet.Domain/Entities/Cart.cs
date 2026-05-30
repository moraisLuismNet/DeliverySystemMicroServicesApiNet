using CartMicroServiceApiNet.Domain.Common;

namespace CartMicroServiceApiNet.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public string UserEmail { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public bool Enabled { get; set; } = true;

        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
