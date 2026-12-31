using System.ComponentModel.DataAnnotations;

namespace RetailPOS.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Username is Required...")]
        public string UserName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Password is Required...")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}