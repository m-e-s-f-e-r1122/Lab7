using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers;

public class BooksController : Controller
{
    private readonly LabContext _context;
    private readonly IWebHostEnvironment _env;

    public BooksController(LabContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // Loads categories into ViewBag (list for display + SelectList for dropdowns)
    private async Task LoadCategories()
    {
        var cats = await _context.categories.ToListAsync();
        ViewBag.Catag = cats;
        ViewBag.CatList = new SelectList(cats, "Id", "category");
    }

    private async Task<string> SaveImage(IFormFile file)
    {
        var dir = Path.Combine(_env.WebRootPath, "images");
        Directory.CreateDirectory(dir);
        var name = Path.GetFileName(file.FileName);
        using var fs = new FileStream(Path.Combine(dir, name), FileMode.Create);
        await file.CopyToAsync(fs);
        return name;
    }

    // ---------------- Lab 4 base actions ----------------
    public async Task<IActionResult> Index()
    {
        await LoadCategories();
        return View(await _context.book.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var bk = await _context.book.FirstOrDefaultAsync(m => m.Id == id);
        if (bk == null) return NotFound();
        await LoadCategories();
        return View(bk);
    }

    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("title,info,price,discount,pubdate,category,bookquantity")] book bk, IFormFile pic)
    {
        if (pic != null && pic.Length > 0) bk.imgfile = await SaveImage(pic);
        _context.Add(bk);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var bk = await _context.book.FindAsync(id);
        if (bk == null) return NotFound();
        await LoadCategories();
        return View(bk);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Id,title,info,price,discount,pubdate,category,bookquantity,imgfile")] book bk, IFormFile pic)
    {
        if (id != bk.Id) return NotFound();
        if (pic != null && pic.Length > 0) bk.imgfile = await SaveImage(pic);   // image update
        _context.Update(bk);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var bk = await _context.book.FirstOrDefaultAsync(m => m.Id == id);
        if (bk == null) return NotFound();
        return View(bk);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var bk = await _context.book.FindAsync(id);
        if (bk != null) _context.book.Remove(bk);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Catalog()
    {
        return View(await _context.book.ToListAsync());
    }

    public async Task<IActionResult> Slider()
    {
        return View(await _context.book.ToListAsync());
    }

    // ---------------- Lab 5 - Part 1: Search ----------------
    // GET: initially returns an empty list
    public async Task<IActionResult> Search()
    {
        await LoadCategories();
        return View(new List<book>());
    }

    // POST: info LIKE '%searchText%'  (parameterised to avoid SQL injection)
    [HttpPost]
    public async Task<IActionResult> Search(string s)
    {
        await LoadCategories();
        var bkItems = await _context.book
            .FromSqlRaw("select * from book where info like {0}", "%" + s + "%")
            .ToListAsync();
        return View(bkItems);
    }

    // ---------------- Lab 5 - Part 2: data from multiple tables ----------------
    public async Task<IActionResult> orderdetails()
    {
        var orBooks = await _context.Orderdetail.FromSqlRaw(
            @"select myorders.Id as Id, usersaccounts.name as customer, book.title as booktitle, myorders.quantity as quantity
              from myorders
              inner join usersaccounts on myorders.custid = usersaccounts.Id
              inner join book on myorders.bookid = book.Id").ToListAsync();
        return View(orBooks);
    }


    // ---------------- Lab 6 - Part 2: Catalogue + detail for buying ----------------
    public async Task<IActionResult> CatalogueBuy()
    {
        if (HttpContext.Session.GetString("Name") == null)
            return RedirectToAction("Login", "UsersAccounts");
        return View(await _context.book.ToListAsync());
    }

    public async Task<IActionResult> BookBuyDetail(int? id)
    {
        if (id == null) return NotFound();
        var bk = await _context.book.FindAsync(id);
        if (bk == null) return NotFound();
        return View(bk);
    }

    // ---------------- Lab 7 - Part 2: cascading lists using API ----------------
    public async Task<IActionResult> SearchAll()
    {
        await LoadCategories();
        return View(new book());
    }

    [HttpPost]
    public async Task<IActionResult> SearchAll(string title)
    {
        await LoadCategories();
        var bk = await _context.book.FirstOrDefaultAsync(b => b.title == title) ?? new book();
        return View(bk);
    }
}
