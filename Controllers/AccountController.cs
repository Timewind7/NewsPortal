using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Api.Data;
using NewsPortal.Api.Models;

namespace NewsPortal.Api.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Сторінка реєстрації
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // POST: Реєстрація
    [HttpPost]
    public async Task<IActionResult> Register(User user)
    {
        Console.WriteLine("=== РЕЄСТРАЦІЯ ===");
        Console.WriteLine($"UserName: {user.UserName}");
        Console.WriteLine($"Email: {user.Email}");
        Console.WriteLine($"Password: {user.Password}");
        
        if (ModelState.IsValid)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == user.Email);
            
            if (existingUser == null)
            {
                user.CreatedAt = DateTime.Now;
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                Console.WriteLine("Користувача створено!");
                return RedirectToAction("Login");
            }
            else
            {
                Console.WriteLine("Email вже існує!");
                ModelState.AddModelError("", "Користувач з таким email вже існує");
            }
        }
        else
        {
            Console.WriteLine("ModelState не валідний!");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"Помилка: {error.ErrorMessage}");
            }
        }
        
        return View(user);
    }

    // GET: Сторінка входу
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // POST: Вхід
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        Console.WriteLine("=== ВХІД ===");
        Console.WriteLine($"Email: {email}");
        Console.WriteLine($"Password: {password}");
        
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
        
        if (user != null)
        {
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.UserName);
            Console.WriteLine($"Користувач {user.UserName} увійшов!");
            return RedirectToAction("Index", "Home");
        }
        
        Console.WriteLine("Невірний email або пароль!");
        ViewBag.Error = "Невірний email або пароль";
        return View();
    }

    // GET: Профіль
    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login");
        }
        
        var user = await _context.Users.FindAsync(int.Parse(userId));
        if (user == null)
        {
            return RedirectToAction("Login");
        }
        
        var articlesCount = await _context.Articles
            .Where(a => a.UserId == user.Id)
            .CountAsync();
        
        ViewBag.ArticlesCount = articlesCount;
        
        return View(user);
    }

    // Вихід
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}