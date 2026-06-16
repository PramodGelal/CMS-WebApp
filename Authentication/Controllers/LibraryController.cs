using Authentication.Data;
using Authentication.Models;
using Authentication.Services.LibraryServices;
using Authentication.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Authentication.Controllers
{
    public class LibraryController : Controller
    {
        private readonly ILibraryService _libraryService;
        private readonly ApplicationDbContext _context;

        public LibraryController(ILibraryService libraryService, ApplicationDbContext context)
        {
            _libraryService = libraryService;
            _context = context;
        }

        // Main view - loads courses for first dropdown
        public async Task<IActionResult> LibraryData()
        {
            var viewModel = new LibraryViewModel
            {
                Courses = await _context.Courses.ToListAsync()
            };

            ViewBag.TotalMembers = await _context.Users.CountAsync();
            ViewBag.TotalSubjects = await _context.Subjects.CountAsync();
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalPrice = await _context.Books.SumAsync(b => b.Price ?? 0);
            return View(viewModel);
        }

        // Cascade dropdowns
        [HttpGet]
        public async Task<IActionResult> GetSemesters(int courseId)
        {
            var semesters = await _libraryService.GetSemestersByCourseAsync(courseId);
            return Json(semesters.Select(s => new { s.Id, s.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> GetSubjects(int semesterId)
        {
            var subjects = await _libraryService.GetSubjectsBySemesterAsync(semesterId);
            return Json(subjects.Select(s => new { s.Id, s.Name }));
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks(int subjectId)
        {
            var books = await _libraryService.GetBooksBySubjectAsync(subjectId);
            return Json(books.Select(b => new { b.Id, b.Name, b.Publication, b.Price }));
        }

        // CRUD
        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookDto book, int subjectId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newBook = new Book
            {
                Name = book.Name,
                Publication = book.Publication,
                Price = book.Price
            };

            await _libraryService.AddBookAsync(newBook, subjectId);
            return Ok(new { newBook.Id, newBook.Name, newBook.Publication, newBook.Price });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBook([FromBody] Book book)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _libraryService.UpdateBookAsync(book);
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBook([FromBody] int id)
        {
            await _libraryService.DeleteBookAsync(id);
            return Ok();
        }

        public class BookDto
        {
            public string? Name { get; set; }
            public string? Publication { get; set; }
            public decimal? Price { get; set; }
        }
    }
}
