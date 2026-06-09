using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DAL;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members.ToListAsync();
            await _context.SaveChangesAsync();
            return View(members);
        }
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return View();
            }
            Member member = await _context.Members.FindAsync(id);
            await _context.SaveChangesAsync();
            return View(member);




        }

       
    }
}
