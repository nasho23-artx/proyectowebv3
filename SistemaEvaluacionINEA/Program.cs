using Microsoft.AspNetCore.Authentication.Cookies;
using SistemaEvaluacionINEA.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configurar conexión a la base de datos
DatabaseHelper.ConnectionString = builder.Configuration.GetConnectionString("SupabaseConnection");

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers(); // Habilitar API Controllers

// Configurar Autenticación con Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Importante: Authentication debe ir antes de Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.MapControllers(); // Mapear controladores

app.Run();
