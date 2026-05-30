using System.ComponentModel.DataAnnotations;

namespace UsersManagementMicroServiceApiNet.Application;

public class ChangePasswordDTO
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "New password is required")]
    [MinLength(6, ErrorMessage = "New password must be at least 6 characters")]
    public string NewPassword { get; set; } = null!;
}
