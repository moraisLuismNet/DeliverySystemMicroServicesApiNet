namespace UsersManagementMicroServiceApiNet.Application.Interfaces
{
    public interface IOpenWAService
    {
        Task<string?> CreateSession(string name);
        Task<bool> StartSession(string sessionId);
        Task<string?> GetQrCode(string sessionId);
        Task<bool> ResetSession(string sessionId);
        Task<(string Status, string? Phone)> GetSessionStatus(string sessionId);
    }
}
