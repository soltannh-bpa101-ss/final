using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Account
{
    public class LoginVM
    {
        [Required(ErrorMessage ="Email is reuqired")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is required")]
        public string  Passsword{ get; set; }
    }
}
