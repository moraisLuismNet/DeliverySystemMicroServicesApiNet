namespace CartMicroServiceApiNet.Application.Interfaces
{
    public interface IAlertService
    {
        Task SendLowStockAlertAsync(int menuItemId, string menuItemName, int currentStock);
    }
}
