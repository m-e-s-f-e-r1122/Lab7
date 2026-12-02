using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BKController : ControllerBase
{
    private readonly LabContext _context;

    public BKController(LabContext context)
    {
        _context = context;
    }

    // POST api/BK  -> insert a new item
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] items it)
    {
        _context.items.Add(it);
        await _context.SaveChangesAsync();
        return Ok(it);
    }

    // GET api/BK?title=xxx  -> retrieve a single item
    [HttpGet]
    public async Task<IActionResult> Get(string title)
    {
        var it = await _context.items.FirstOrDefaultAsync(i => i.title == title);
        if (it == null) return NotFound();
        return Ok(it);
    }
}
