using OrdersMicroServiceApiNet.Application.DTOs;
using OrdersMicroServiceApiNet.Application.Interfaces;
using OrdersMicroServiceApiNet.Application.Mappings;
using OrdersMicroServiceApiNet.Domain.Entities;
using OrdersMicroServiceApiNet.Domain.Interfaces;

namespace OrdersMicroServiceApiNet.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IUserService _userService;
        private readonly IEmailService _emailService;
        private readonly IWhatsAppService _whatsAppService;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            IUserService userService,
            IEmailService emailService,
            IWhatsAppService whatsAppService)
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _userService = userService;
            _emailService = emailService;
            _whatsAppService = whatsAppService;
        }

        public async Task<IEnumerable<OrderDTO>?> GetAll()
        {
            var orders = await _orderRepository.GetAll();
            var dtos = orders.Select(o => o.ToDTO()).ToList();
            await EnrichOrders(dtos);
            return dtos;
        }

        public async Task<IEnumerable<OrderDTO>?> GetByUser(string userEmail)
        {
            var user = await _userService.GetUserByEmail(userEmail);
            if (user == null) return null;

            var orders = await _orderRepository.GetByUserId(userEmail);
            var dtos = orders.Select(o => o.ToDTO()).ToList();
            await EnrichOrders(dtos);
            return dtos;
        }

        public async Task<OrderDTO?> GetById(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) return null;

            var dto = order.ToDTO();
            await EnrichOrder(dto);
            return dto;
        }

        public async Task<OrderDTO?> Create(string userEmail, CreateOrderDTO dto)
        {
            var user = await _userService.GetUserByEmail(userEmail);
            if (user == null) throw new ArgumentException("User not found");

            var totalAmount = dto.Items.Sum(i => i.Quantity * i.UnitPrice);

            var order = new Order
            {
                UserId = userEmail,
                Status = "Pending",
                RestaurantId = dto.RestaurantId,
                RestaurantName = dto.RestaurantName,
                DeliveryAddress = dto.DeliveryAddress,
                Reference = dto.Reference,
                Origin = dto.Origin,
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Items = dto.Items.Select(i => new OrderItem
                {
                    MenuItemId = i.MenuItemId,
                    MenuItemName = i.MenuItemName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            await _orderRepository.Add(order);
            await _orderRepository.Save();

            var orderDto = order.ToDTO();
            await EnrichOrder(orderDto);
            return orderDto;
        }

        public async Task<OrderDTO?> Confirm(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) return null;

            if (order.Status != "Pending")
                throw new InvalidOperationException($"Order cannot be confirmed because current status is '{order.Status}'");

            order.Status = "Confirmed";
            order.ConfirmedAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            _orderRepository.Update(order);
            await _orderRepository.Save();

            await _emailService.SendEmailAsync(
                order.UserId,
                "Order Confirmed",
                $"Your order #{order.Id} has been confirmed.",
                "order_confirmed",
                order.Id);

            var dto = order.ToDTO();
            await EnrichOrder(dto);
            return dto;
        }

        public async Task<OrderDTO?> UpdateStatus(int orderId, string status)
        {
            var validStatuses = new[] { "Pending", "Confirmed", "Preparing", "InDelivery", "Delivered", "Cancelled", "Paid" };
            if (!validStatuses.Contains(status))
                throw new InvalidOperationException($"Invalid status '{status}'. Valid statuses: {string.Join(", ", validStatuses)}");

            var order = await _orderRepository.GetById(orderId);
            if (order == null) return null;

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            if (status == "Delivered")
                order.DeliveredAt = DateTime.UtcNow;

            _orderRepository.Update(order);
            await _orderRepository.Save();

            if (status == "Paid")
            {
                var user = await _userService.GetUserByEmail(order.UserId);
                var items = await _orderItemRepository.GetByOrderId(order.Id);

                var emailBody = BuildInvoiceEmailHtml(user?.Name ?? "Customer", order, items);
                await _emailService.SendEmailAsync(
                    order.UserId,
                    "Order Confirmation - Payment Received",
                    emailBody,
                    "payment_received",
                    order.Id);

                if (user != null && !string.IsNullOrEmpty(user.PhoneNumber))
                {
                    var scheduledAt = DateTime.UtcNow.AddMinutes(10);
                    await _whatsAppService.SendOrderNotificationAsync(user.PhoneNumber, order.Id, user.Name, scheduledAt);
                }
            }

            var dto = order.ToDTO();
            await EnrichOrder(dto);
            return dto;
        }

        public async Task<OrderDTO?> Pay(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) return null;

            if (order.Status != "Confirmed")
                throw new InvalidOperationException($"Order cannot be paid because current status is '{order.Status}'");

            order.Status = "Paid";
            order.UpdatedAt = DateTime.UtcNow;

            _orderRepository.Update(order);
            await _orderRepository.Save();

            await _emailService.SendEmailAsync(
                order.UserId,
                "Payment Received",
                $"Your payment for order #{order.Id} has been received.",
                "payment_received",
                order.Id);

            var dto = order.ToDTO();
            await EnrichOrder(dto);
            return dto;
        }

        public async Task<OrderDTO?> Cancel(int orderId)
        {
            var order = await _orderRepository.GetById(orderId);
            if (order == null) return null;

            if (order.Status == "Delivered" || order.Status == "Cancelled")
                throw new InvalidOperationException($"Order cannot be cancelled because current status is '{order.Status}'");

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            _orderRepository.Update(order);
            await _orderRepository.Save();

            var dto = order.ToDTO();
            await EnrichOrder(dto);
            return dto;
        }

        private static string BuildInvoiceEmailHtml(string customerName, Order order, IEnumerable<OrderItem> items)
        {
            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; color: #333; max-width: 600px; margin: 0 auto; border: 1px solid #eee; padding: 20px; border-radius: 10px;'>
                    <h1 style='color: #4CAF50; text-align: center;'>Order Confirmation</h1>
                    <p>Dear {customerName},</p>
                    <p>Your payment has been received and your order is now confirmed. Thank you for your purchase!</p>

                    <div style='background-color: #f9f9f9; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                        <p style='margin: 0;'><strong>Order ID:</strong> #{order.Id}</p>
                        <p style='margin: 5px 0 0 0;'><strong>Date:</strong> {order.ConfirmedAt?.ToString("f") ?? DateTime.UtcNow.ToString("f")}</p>
                        <p style='margin: 5px 0 0 0;'><strong>Restaurant:</strong> {order.RestaurantName}</p>
                    </div>

                    <table style='width: 100%; border-collapse: collapse; margin-top: 20px;'>
                        <thead>
                            <tr style='background-color: #4CAF50; color: white;'>
                                <th style='padding: 10px; text-align: left;'>Item</th>
                                <th style='padding: 10px; text-align: center;'>Qty</th>
                                <th style='padding: 10px; text-align: right;'>Price</th>
                                <th style='padding: 10px; text-align: right;'>Subtotal</th>
                            </tr>
                        </thead>
                        <tbody>";

            foreach (var item in items)
            {
                emailBody += $@"
                            <tr style='border-bottom: 1px solid #eee;'>
                                <td style='padding: 10px;'><strong>{item.MenuItemName}</strong></td>
                                <td style='padding: 10px; text-align: center;'>{item.Quantity}</td>
                                <td style='padding: 10px; text-align: right;'>{item.UnitPrice:C}</td>
                                <td style='padding: 10px; text-align: right;'>{(item.Quantity * item.UnitPrice):C}</td>
                            </tr>";
            }

            emailBody += $@"
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan='3' style='padding: 15px 10px; text-align: right; font-weight: bold;'>Total:</td>
                                <td style='padding: 15px 10px; text-align: right; font-weight: bold; color: #4CAF50; font-size: 1.2em;'>{order.TotalAmount:C}</td>
                            </tr>
                        </tfoot>
                    </table>

                    <p style='margin-top: 30px;'>Thank you for choosing <strong>Delivery System</strong>. If you have any questions, please reply to this email.</p>
                    <hr style='border: 0; border-top: 1px solid #eee; margin: 20px 0;' />
                    <p style='font-size: 0.8em; color: #999; text-align: center;'>This is an automated message, please do not reply directly if you need support.</p>
                </div>";

            return emailBody;
        }

        private async Task EnrichOrders(List<OrderDTO> dtos)
        {
            foreach (var dto in dtos)
            {
                await EnrichOrder(dto);
            }
        }

        private async Task EnrichOrder(OrderDTO dto)
        {
            if (dto == null) return;

            var user = await _userService.GetUserByEmail(dto.UserId);
            if (user != null)
            {
                dto.UserName = user.Name;
            }
        }
    }
}
