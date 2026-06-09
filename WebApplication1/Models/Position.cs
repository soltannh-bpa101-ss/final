using WebApplication1.Models.Base;

namespace WebApplication1.Models
{
    public class Position :BaseEntity
    {
        public string Name { get; set; }
        public List<Member> Members { get; set; }
    }
}
