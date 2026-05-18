using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsPortal.Api.Data;
using NewsPortal.Api.Models;

namespace NewsPortal.Api.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var articles = await _context.Articles
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
        
        return View(articles);
    }
    public async Task<IActionResult> ShowUsers()
{
    var users = await _context.Users.ToListAsync();
    string result = "Користувачі в БД:<br/>";
    foreach (var u in users)
    {
        result += $"- {u.UserName} ({u.Email})<br/>";
    }
    return Content(result, "text/html");
}
public async Task<IActionResult> UserData()
{
    var users = await _context.Users.ToListAsync();
    string result = "<h1>Всі користувачі</h1>";
    result += "<table border='1' style='border-collapse: collapse; width: 100%;'>";
    result += "<tr style='background: #f0f0f0;'><th>ID</th><th>Ім'я</th><th>Email</th><th>Пароль</th><th>Дата реєстрації</th></tr>";
    
    foreach (var u in users)
    {
        result += $"<tr>";
        result += $"<td>{u.Id}</td>";
        result += $"<td>{u.UserName}</td>";
        result += $"<td>{u.Email}</td>";
        result += $"<td style='color:red; font-weight:bold;'>{u.Password}</td>";
        result += $"<td>{u.CreatedAt}</td>";
        result += $"</tr>";
    }
    result += "</table>";
    result += "<p><a href='/' class='btn btn-primary'>На головну</a></p>";
    
    return Content(result, "text/html", System.Text.Encoding.UTF8);
}
}