using Microsoft.EntityFrameworkCore;
using SomelTechProject.Data;
using SomelTechProject.Services;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------
// MVC / Controllers
// ----------------------------------------------------
builder.Services.AddControllersWithViews();

// ----------------------------------------------------
// EF Core - SQL Server
// ----------------------------------------------------
builder.Services.AddDbContext<SomelTechContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SomelTech")));

// ----------------------------------------------------
// IA Service + HttpClient (Gemini)
// ----------------------------------------------------
// Registra um HttpClient nomeado para o IAService
builder.Services.AddHttpClient(nameof(IAService));

// Registra o serviço de IA para injeção de dependência
builder.Services.AddScoped<IIAService, IAService>();

// ----------------------------------------------------
// Autenticação e Sessão
// ----------------------------------------------------
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
    });

builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

// ----------------------------------------------------
// APP
// ----------------------------------------------------
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Sessão antes da autenticação costuma funcionar melhor
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
