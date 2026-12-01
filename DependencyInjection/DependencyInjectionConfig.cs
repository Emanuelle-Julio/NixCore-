using Microsoft.EntityFrameworkCore;
using NixCore.Interfaces;
using NixCore.Data;
using NixCore.Services;

public static class DependencyInjectionConfig
{
    public static IServiceCollection AddNixCoreServices(this IServiceCollection services, string caminhoBanco)
    {
        services.AddDbContext<NixCoreContext>(options => options.UseSqlite($"Data Source={caminhoBanco}"));

        services.AddScoped<ICategoria, CategoriaService>();

        services.AddScoped<ILancamento, LancamentoService>();

        return services;
    }
}