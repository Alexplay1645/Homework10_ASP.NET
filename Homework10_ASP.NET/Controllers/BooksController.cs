using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class BooksController : Controller
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
    {
        var books = await _context.Books
            .AsNoTracking()
            .ToListAsync();

        return View(books);
    }



    public async Task<IActionResult> Details(int id)
    {
        var book = await _context.Books
            .Include(b => b.Comments)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return NotFound();

        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(int bookId, string userName, string content)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(content))
        {
            return RedirectToAction("Details", new { id = bookId });
        }

        var comment = new Comment
        {
            BookId = bookId,
            UserName = userName,
            Content = content
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", new { id = bookId });
    }
}
