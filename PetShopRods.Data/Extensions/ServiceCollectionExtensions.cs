using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetShopRods.Data.Context;
using PetShopRods.Data.Repositories;
using PetShopRods.Domain.Interfaces;

namespace PetShopRods.Data.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra tudo o que o projeto Data oferece (DbContext + repositórios).
    /// Assim o Program.cs do Web não precisa conhecer o Npgsql nem as classes concretas.
    /// </summary>
    public static IServiceCollection AddDataLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDataContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IProdutoRepository, ProdutoRepository>();

        return services;
    }
}
