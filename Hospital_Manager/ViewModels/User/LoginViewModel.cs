using System.ComponentModel.DataAnnotations;

namespace Hospital_Manager.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage="Enter user name!")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Enter user password!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
