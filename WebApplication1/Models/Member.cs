using WebApplication1.Models.Base;

namespace WebApplication1.Models
{
    public class Member: BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Description { get; set; }
        public string PositionId { get; set; }
        public Position Position  { get; set; }
        public string?  ImageUrl { get; set; }
    }
}
