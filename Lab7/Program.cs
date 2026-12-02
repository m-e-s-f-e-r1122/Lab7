using Microsoft.EntityFrameworkCore;
using Lab7.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LabContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LabContext")
        ?? throw new InvalidOperationException("Connection string 'LabContext' not found.")));

// Controllers (MVC + API)
builder.Services.AddControllersWithViews();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(o =>
{
    o.AddPolicy("_myAllowSpecificOrigins", p =>
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

// Session (from Lab 6)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Books/Index");
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors("_myAllowSpecificOrigins");
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=UsersAccounts}/{action=Login}/{id?}");

app.Run();
