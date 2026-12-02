using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers;

public class bookordersController : Controller
{
    private readonly LabContext _context;

    public bookordersController(LabContext context)
    {
        _context = context;
    }

    // reads the cart stored in the session
    private List<buybook> GetCart()
    {
        var sessionString = HttpContext.Session.GetString("Cart");
        if (sessionString is not null)
            return JsonSerializer.Deserialize<List<buybook>>(sessionString);
        return new List<buybook>();
    }

    private void SaveCart(List<buybook> cart)
    {
        HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
    }

    // list of all orders
    public async Task<IActionResult> Index()
    {
        return View(await _context.bookorder.ToListAsync());
    }

    // ---------- Add a book to the cart ----------
    [HttpPost]
    public async Task<IActionResult> cartadd(int bookId, int quantity)
    {
        if (HttpContext.Session.GetString("Name") == null)
            return RedirectToAction("Login", "UsersAccounts");

        await HttpContext.Session.LoadAsync();
        var Bbks = GetCart();

        var bk = await _context.book.FindAsync(bookId);
        if (bk == null) return NotFound();
        if (quantity < 1) quantity = 1;

        var existing = Bbks.FirstOrDefault(x => x.Title == bk.title);
        if (existing != null)
        {
            existing.quant += quantity;
        }
        else
        {
            Bbks.Add(new buybook
            {
                Title = bk.title,
                Price = bk.price,
                quant = quantity
            });
        }

        SaveCart(Bbks);
        return RedirectToAction("CartBuy");
    }

    // ---------- Show the cart ----------
    public async Task<IActionResult> CartBuy()
    {
        if (HttpContext.Session.GetString("Name") == null)
            return RedirectToAction("Login", "UsersAccounts");

        await HttpContext.Session.LoadAsync();
        return View(GetCart());
    }

    // ---------- Part 3: complete the purchase ----------
    public async Task<IActionResult> Buy()
    {
        var ctname = HttpContext.Session.GetString("Name");
        if (ctname == null) return RedirectToAction("Login", "UsersAccounts");

        await HttpContext.Session.LoadAsync();
        var Bbks = GetCart();

        if (Bbks.Count == 0)
        {
            ViewData["message"] = "Your cart is empty";
            return View("CartBuy", Bbks);
        }

        // create the order header
        var bkorder = new bookorder
        {
            custname = ctname,
            total = 0,
            orderdate = DateTime.Today
        };
        _context.bookorder.Add(bkorder);
        await _context.SaveChangesAsync();
        int ordid = bkorder.Id;

        decimal tot = 0;
        foreach (var bk in Bbks.ToList())
        {
            // order line
            _context.orderline.Add(new orderline
            {
                orderid = ordid,
                itemname = bk.Title,
                itemquant = bk.quant,
                itemprice = bk.Price
            });

            // decrease the stock of the book
            var bKK = await _context.book.FirstOrDefaultAsync(b => b.title == bk.Title);
            if (bKK != null)
            {
                bKK.bookquantity = bKK.bookquantity - bk.quant;
                _context.Update(bKK);
            }

            tot = tot + (bk.quant * bk.Price);
        }

        bkorder.total = Convert.ToInt32(tot);
        _context.Update(bkorder);
        await _context.SaveChangesAsync();

        // empty the cart
        SaveCart(new List<buybook>());

        TempData["message"] = "Thank you See you again";
        return RedirectToAction("MyOrder");
    }

    // ---------- My orders (of the logged-in customer) ----------
    public async Task<IActionResult> MyOrder()
    {
        var ctname = HttpContext.Session.GetString("Name");
        if (ctname == null) return RedirectToAction("Login", "UsersAccounts");

        var orders = await _context.bookorder
            .FromSqlRaw("select * from bookorder where custname = {0}", ctname)
            .ToListAsync();
        return View(orders);
    }

    // ---------- Order details (lines) ----------
    public async Task<IActionResult> Orderline(int? orid)
    {
        var buybk = await _context.orderline
            .FromSqlRaw("select * from orderline where orderid = {0}", orid)
            .ToListAsync();
        return View(buybk);
    }
}
