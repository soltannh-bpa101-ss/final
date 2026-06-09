using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication1.Areas.Admin.ViewModels.Position;
using WebApplication1.DAL;
using WebApplication1.Models;

namespace WebApplication1.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _context;
        public PositionController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _context.Positions.ToListAsync();
            return View(positions);
        }
        public async Task<IActionResult> Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreatePositionVM positionVM)
        {
            if(!ModelState.IsValid) return View(positionVM);
            Position? position = new Position()
            {
                Name = positionVM.Name
            };
            await _context.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Position position = await _context.Positions.FindAsync(id);
            position.IsDeleted=true; 
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            Position position = await _context.Positions.FindAsync(id);
            position.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Update(int? id)
        {
            Position position = await _context.Positions.FindAsync(id);
            UpdatePositionVM updateVM = new UpdatePositionVM()
            { 
             Id=position.Id, 
             Name=position.Name
            };
           
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            Position position = await _context.Positions.FindAsync(positionVM.Id);

            position.Name = positionVM.Name;
       
             //_context.Update(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
