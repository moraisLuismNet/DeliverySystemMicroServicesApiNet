using Microsoft.EntityFrameworkCore;
using OrdersMicroServiceApiNet.Domain.Entities;
using OrdersMicroServiceApiNet.Domain.Interfaces;
using OrdersMicroServiceApiNet.Infrastructure.Data;

namespace OrdersMicroServiceApiNet.Infrastructure.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly OrdersContext _context;

        public OrderItemRepository(OrdersContext context)
        {
            _context = context;
        }

        public async Task<OrderItem?> GetById(int id)
        {
            return await _context.OrderItems.FindAsync(id);
        }

        public async Task<IEnumerable<OrderItem>> GetByOrderId(int orderId)
        {
            return await _context.OrderItems
                .Where(oi => oi.OrderId == orderId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task Add(OrderItem entity)
        {
            await _context.OrderItems.AddAsync(entity);
        }

        public void Update(OrderItem entity)
        {
            _context.OrderItems.Update(entity);
        }

        public void Delete(OrderItem entity)
        {
            _context.OrderItems.Remove(entity);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
