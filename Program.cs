using Microsoft.EntityFrameworkCore;
using NixCore.Data;
using NixCore.Interfaces;
using NixCore.Services;

var builder = WebApplication.CreateBuilder(args);

// Registrar MVC
builder.Services.AddControllersWithViews();

// Injeção de dependência
builder.Services.AddScoped<ICategoria, CategoriaService>();
builder.Services.AddScoped<ILancamento, LancamentoService>();

// Criar diretório do banco local
var diretorioBanco = Path.Combine(
    builder.Environment.ContentRootPath,
    "App_Data"
);

Directory.CreateDirectory(diretorioBanco);

// Caminho físico do banco
var caminhoBanco = Path.Combine(
    diretorioBanco,
    "nixcore.db"
);

// Configurar conexão SQLite
builder.Services.AddDbContext<NixCoreContext>(options => options.UseSqlite($"Data Source={caminhoBanco}")
);

var app = builder.Build();

// Configurar pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
).WithStaticAssets();

app.Run();
