using FinalExam.Areas.Admin.ViewModels;
using FinalExam.DAL;
using FinalExam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace FinalExam.Areas.Admin.Controllers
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
            List<Position> positions = await  _context.Positions.ToListAsync();
            return View(positions);
            ;
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVM positionVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Position position = new Position
            {
                Name = positionVM.Name
            };

            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }
            position.IsDeleted = true;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            if (id == null) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }
            position.IsDeleted = false;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            if (id == null) return NotFound();
            Position position = await _context.Positions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }
            UpdatePositionVM positionVM = new UpdatePositionVM
            {
                Id = position.Id,
                Name = position.Name
            };
            return View(positionVM);
        }
        public async Task<IActionResult> Update(UpdatePositionVM positionVM)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Position oldposition = await _context.Positions.FindAsync(positionVM.Id);
            if (oldposition == null)
            {
                return NotFound();
            }
            oldposition.Name = positionVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}



