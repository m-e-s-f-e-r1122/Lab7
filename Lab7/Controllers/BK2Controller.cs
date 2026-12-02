using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers;

[Route("api/BK2")]
[ApiController]
public class BK2Controller : ControllerBase
{
    private readonly LabContext _context;

    public BK2Controller(LabContext context)
    {
        _context = context;
    }

    // GET api/BK2/1  -> receives a category id, returns a list of book titles
    [HttpGet("{catid:int}")]
    public async Task<ActionResult<List<MyBook>>> Get(int catid)
    {
        return await _context.book
            .Where(b => b.category == catid)
            .Select(b => new MyBook { Title = b.title })
            .ToListAsync();
    }
}
