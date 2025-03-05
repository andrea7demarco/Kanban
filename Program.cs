using proyecto.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

string CadenaDeConexion = builder.Configuration.GetConnectionString("SqliteConexion")!.ToString();

builder.Services.AddSingleton<string>(CadenaDeConexion);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        //xq no login/index?
        options.LoginPath = "/Login"; // Ruta para redirigir a los usuarios no autenticados
        options.AccessDeniedPath = "/Home/AccesDenied"; // Ruta para redirigir a los usuarios no autorizados
        options.Cookie.HttpOnly = true; // Protege la cookie de acceso desde JavaScript
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Usar solo en HTTPS
        options.SlidingExpiration = true; // Renovar la cookie si el usuario está activo
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Tiempo de expiración de la cookie
    });


// Configurar la autorización basada en roles
builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // Políticas personalizadas para roles
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Administrador"));
    options.AddPolicy("OperadorOnly", policy => policy.RequireRole("Operador"));
});


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ITablerosRepository, TablerosRepository>();
builder.Services.AddScoped<ITareasRepository, TareasRepository>();
builder.Services.AddScoped<IUsuariosRepository, UsuariosRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseSession();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();



app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/Tableros");
        return;
    }
    await next();
});


app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tableros}/{action=Index}/{id?}");
app.Run();
