using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class LoginViewModel
    {

            [Required(ErrorMessage = "Please type in a user name")]
            [DataType(DataType.Text)]
            public string UserName { get; set; }

            [Required(ErrorMessage = "Please type in a password")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

    }
}
