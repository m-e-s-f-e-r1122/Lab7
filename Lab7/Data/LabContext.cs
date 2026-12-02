using Microsoft.EntityFrameworkCore;
using Lab7.Models;

namespace Lab7.Data;

public class LabContext : DbContext
{
    public LabContext(DbContextOptions<LabContext> options) : base(options)
    {
    }

    public DbSet<book> book { get; set; } = default!;
    public DbSet<mycata> categories { get; set; }
    public DbSet<orderdetail> Orderdetail { get; set; }
    public DbSet<usersaccounts> usersaccounts { get; set; }
    public DbSet<bookorder> bookorder { get; set; }
    public DbSet<orderline> orderline { get; set; }
    public DbSet<items> items { get; set; }
}
