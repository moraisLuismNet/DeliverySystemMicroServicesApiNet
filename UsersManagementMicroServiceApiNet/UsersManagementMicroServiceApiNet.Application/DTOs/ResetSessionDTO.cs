using System.ComponentModel.DataAnnotations;

namespace UsersManagementMicroServiceApiNet.Application
{
    public class ResetSessionDTO
    {
        [Required]
        public required string SessionId { get; set; }
    }
}
