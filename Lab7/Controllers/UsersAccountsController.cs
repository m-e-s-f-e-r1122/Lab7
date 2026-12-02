using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;

namespace Lab7.Controllers;

public class UsersAccountsController : Controller
{
    private readonly LabContext _context;

    public UsersAccountsController(LabContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string name, string pass)
    {
        var user = await _context.usersaccounts
            .FirstOrDefaultAsync(u => u.name == name && u.pass == pass);

        if (user == null)
        {
            ViewData["Message"] = "Invalid username or password";
            return View();
        }

        await HttpContext.Session.LoadAsync();
        HttpContext.Session.SetInt32("ID", user.Id);
        HttpContext.Session.SetString("Name", user.name);
        HttpContext.Session.SetString("Role", user.role);

        return RedirectToAction("CatalogueBuy", "Books");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
