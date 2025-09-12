using System.ComponentModel.DataAnnotations;

namespace FinalProjectApp.ViewModels.Account
{
    public class UserRoleVM
    {
        [Required(ErrorMessage = "Please select a user")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a role")]
        public string RoleId { get; set; } = string.Empty;
    }
}
