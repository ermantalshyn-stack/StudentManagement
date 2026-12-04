using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
        {
            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(s =>
                    s.FirstName.Contains(searchString) ||
                    s.LastName.Contains(searchString) ||
                    s.Specialty.Contains(searchString));
            }

            pageNumber = Math.Max(pageNumber, 1);

            const int pageSize = 5;

            var totalCount = await query.CountAsync();

            var students = await query
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.SearchString = searchString;
            ViewBag.PageNumber = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            return View(students);
        }
    // Студент қосу беті
public IActionResult Create()
{
    return View();
}
// Жаңа студентті сақтау
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(Student student, IFormFile? imageFile)
{
    if (imageFile != null && imageFile.Length > 0)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension) ||
    imageFile.Length > 2 * 1024 * 1024 ||
    (imageFile.ContentType != "image/jpeg" &&
     imageFile.ContentType != "image/png"))
{
    ModelState.AddModelError("", "Тек JPEG және PNG форматындағы, көлемі 2 МБ-қа дейінгі сурет жүктеңіз.");

    return View(student);
}

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        Directory.CreateDirectory(uploadsFolder);

        var fileName = Guid.NewGuid().ToString() + extension;
        var filePath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(stream);
        }

        student.ProfileImagePath = "/uploads/" + fileName;
    }

    _context.Students.Add(student);
    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
     }
  }
} 