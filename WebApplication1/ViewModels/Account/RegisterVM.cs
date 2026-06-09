using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels.Account
{
    public record RegisterVM
    {
        [Required(ErrorMessage ="UserName is required")]
        [MinLength(3,ErrorMessage ="Username can not exceed in 3 characters")]
        [StringLength(30,ErrorMessage ="UserName can not exceed in 30 characters")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Name can not exceed in 30 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "SurNmae is required")]
        [MinLength(3, ErrorMessage = "Surname can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "SurName can not exceed in 30 characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [MinLength(3, ErrorMessage = "Email can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Email can not exceed in 30 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage ="Password is required")]
        public string Pasword { get; set; }

        [Required(ErrorMessage ="Password is reuired")]
        [Compare("Pasword",ErrorMessage ="Password is not same")]
        public string ConfirmPassword { get; set; }
    }
}
