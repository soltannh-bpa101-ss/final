using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name can not exceed in 3 characters")]
        [StringLength(30, ErrorMessage = "Name can not exceed in 30 characters")]
        public string Name { get; set; }
    }
}
