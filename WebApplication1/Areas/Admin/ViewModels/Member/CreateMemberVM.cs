using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Areas.Admin.ViewModels.Member
{
    public class CreateMemberVM
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Name can not exceed in 30 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "surname is required")]
        [MinLength(3, ErrorMessage = "Name can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Name can not exceed in 30 characters")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "description is required")]
        [MinLength(3, ErrorMessage = "Name can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Name can not exceed in 30 characters")]
        public string Description { get; set; }

        [Required(ErrorMessage = "position is required")]
        public string PositionId { get; set; }

        public IFormFile formFile { get; set; }
        public string? ImageUrl { get; set; }
    }
}
