using System.ComponentModel.DataAnnotations;

namespace Homework16_ASP.NET.ViewModels
{
    public class EditProfileViewModel
    {
        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }
    }
}
