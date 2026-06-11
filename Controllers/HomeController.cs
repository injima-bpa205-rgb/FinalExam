using FinalExam.DAL;
using FinalExam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Controllers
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
            List<Member> members = _context.Members.Include(m => m.Position).ToList();

            return View(members);
        }
        public async Task<IActionResult> Details(int id)
        {
            if (id == null) return NotFound();
            Member member = await _context.Members.Include(m => m.Position).FirstOrDefaultAsync(m => m.Id == id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
    }
}

