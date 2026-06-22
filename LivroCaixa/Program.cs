using LivroCaixa.Data;
using LivroCaixa.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuração do Banco de Dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 2. Configuração do Identity (Ajustado para Gisanet)
builder.Services.AddDefaultIdentity<IdentityUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false; // Facilitando senhas para a fase de testes
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Suporte ao Filtro Global e Multi-tenancy
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllersWithViews();

// 4. Injeção de Dependência
builder.Services.AddScoped<ILivroCaixaService, LivroCaixaService>();

// 5. CONFIGURAÇÃO DE REDIRECIONAMENTO COMERCIAL
// Isso garante que se o usuário tentar acessar qualquer página sem logar, 
// ele será mandado para a tela de Login do Identity.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllers();

// 6. Rota Principal
// Mantemos o Dashboard como destino. O atributo [Authorize] no controller 
// fará o trabalho de "chamar" o login por trás das cortinas.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages().WithStaticAssets();

app.Run();