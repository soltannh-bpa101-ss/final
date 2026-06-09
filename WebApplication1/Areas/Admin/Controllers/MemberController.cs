using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Areas.Admin.ViewModels.Member;
using WebApplication1.DAL;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public MemberController(AppDbContext context ,IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members
                .Include(m=>m.Position)
                .ToListAsync();
         
            return View(members);
        }

        public async Task<IActionResult> Add()
        {
            ViewBag.Positions = _context.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(CreateMemberVM memberVM)
        {
            if (memberVM.formFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("formFile", "max be 2 mb");
            }
            if (memberVM.formFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("formFile", "image required");
            }
            if (memberVM.formFile == null)
            {
                ModelState.AddModelError("formFile", "image required");
            }
            ViewBag.Positions = _context.Positions.ToListAsync();
            if (!ModelState.IsValid) return View(memberVM);
            Member member = new Member()
            {
                Name = memberVM.Name,
                Surname = memberVM.Surname,
                Description = memberVM.Description,
                PositionId = memberVM.PositionId
            };
            //member.ImageUrl=memberVM.formFile("uploads/members")
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            ViewBag.Positions = _context.Positions.ToListAsync();
            Member member= await _context.Members.FindAsync(id);
            member.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Restore(int? id)
        {
            ViewBag.Positions = _context.Positions.ToListAsync();
            Member member = await _context.Members.FindAsync(id);
            member.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
    }
}
