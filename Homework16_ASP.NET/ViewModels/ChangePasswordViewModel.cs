using System.ComponentModel.DataAnnotations;

namespace Homework16_ASP.NET.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string OldPassword { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        [Display(Name = "Confirm New Password")]
        public string ConfirmPassword { get; set; }
        public string CurrentPassword { get; internal set; }
    }
}
