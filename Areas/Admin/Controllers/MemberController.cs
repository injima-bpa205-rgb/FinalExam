using FinalExam.DAL;
using FinalExam.Models;
using FinalExam.utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalExam.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public MemberController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            List<Member> members = await _context.Members.ToListAsync();
            return View(members);
        }
        public IActionResult Create()
        {
            ViewBag.Positions = _context.Positions.Where(p => !p.IsDeleted).ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Member member)
        {
            ViewBag.Positions = _context.Positions.Where(p => !p.IsDeleted).ToList();
            
            if (!ModelState.IsValid)
            {
                return View(member);
            }
            var memberId = member.Id;
            if (member.Image is not null)
            {
                member.ImageUrl = member.Image.UploadImage(_env);
            }

            await _context.Members.AddAsync(member);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            if (id == null) return NotFound();
            Member member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Update(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Member existMember = await _context.Members.FindAsync(member.Id);
            if (existMember == null)
            {
                return NotFound();
            }
            existMember.Name = member.Name;
            existMember.Surname = member.Surname;
            existMember.Description = member.Description;
            existMember.ImageUrl = member.ImageUrl;
            existMember.PositionId = member.PositionId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) return NotFound();
            Member member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            member.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

