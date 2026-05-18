using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Api.Data;
using NewsPortal.Api.Models;

namespace NewsPortal.Api.Controllers;

public class ArticlesController : Controller
{
    private readonly ApplicationDbContext _context;

    public ArticlesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Деталі новини з коментарями
    public async Task<IActionResult> Details(int id)
    {
        var article = await _context.Articles
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id);
        
        if (article == null)
        {
            return NotFound();
        }
        
        var comments = await _context.Comments
            .Include(c => c.User)
            .Where(c => c.ArticleId == id)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
        
        ViewBag.Comments = comments;
        return View(article);
    }

    // GET: Створення новини
    [HttpGet]
    public IActionResult Create()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        return View();
    }

    // POST: Створення новини
    [HttpPost]
    public async Task<IActionResult> Create(Article article)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        article.UserId = int.Parse(userId);
        article.CreatedAt = DateTime.Now;
        
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();
        
        return RedirectToAction("Index", "Home");
    }

    // GET: Редагування новини
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var article = await _context.Articles.FindAsync(id);
        if (article == null || article.UserId != int.Parse(userId))
        {
            return NotFound();
        }
        
        return View(article);
    }

    // POST: Редагування новини
    [HttpPost]
    public async Task<IActionResult> Edit(Article article)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var existingArticle = await _context.Articles.FindAsync(article.Id);
        if (existingArticle == null || existingArticle.UserId != int.Parse(userId))
        {
            return NotFound();
        }
        
        existingArticle.Title = article.Title;
        existingArticle.Content = article.Content;
        
        await _context.SaveChangesAsync();
        
        return RedirectToAction("MyArticles");
    }

    // Мої новини
    public async Task<IActionResult> MyArticles()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var articles = await _context.Articles
            .Where(a => a.UserId == int.Parse(userId))
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
        
        return View(articles);
    }

    // Видалення новини (разом з коментарями)
    public async Task<IActionResult> Delete(int id)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var article = await _context.Articles.FindAsync(id);
        if (article != null && article.UserId == int.Parse(userId))
        {
            // Видаляємо всі коментарі до цієї статті
            var comments = _context.Comments.Where(c => c.ArticleId == id);
            _context.Comments.RemoveRange(comments);
            
            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
        }
        
        return RedirectToAction("MyArticles");
    }

    // Додавання коментаря
    [HttpPost]
    public async Task<IActionResult> AddComment(int articleId, string text)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        if (string.IsNullOrWhiteSpace(text))
        {
            return RedirectToAction("Details", new { id = articleId });
        }
        
        var comment = new Comment
        {
            Text = text,
            ArticleId = articleId,
            UserId = int.Parse(userId),
            CreatedAt = DateTime.Now
        };
        
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        
        return RedirectToAction("Details", new { id = articleId });
    }

    // Видалення коментаря (тільки для автора)
    public async Task<IActionResult> DeleteComment(int id)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }
        
        var comment = await _context.Comments.FindAsync(id);
        if (comment != null && comment.UserId == int.Parse(userId))
        {
            var articleId = comment.ArticleId;
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = articleId });
        }
        
        return RedirectToAction("Index", "Home");
    }
}