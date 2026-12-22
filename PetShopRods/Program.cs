using PetShopRods.Data.Extensions;
using PetShopRods.Domain.Interfaces;
using PetShopRods.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// A connection string NÃO fica em arquivo versionado. Ela vem de:
//   - Desenvolvimento: User Secrets (dotnet user-secrets)
//   - Produção: variável de ambiente ConnectionStrings__DefaultConnection
// Veja docs/configuracao-e-segredos.md
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A connection string 'DefaultConnection' não foi configurada. " +
        "Em desenvolvimento use: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"...\" --project PetShopRods. " +
        "Detalhes em docs/configuracao-e-segredos.md");
}

// Camada Data: DbContext (PostgreSQL) + repositórios
builder.Services.AddDataLayer(connectionString);

// Camada Domain: serviços com as regras de negócio
builder.Services.AddScoped<IProdutoService, ProdutoService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Números do formulário chegam no formato "12.50" (padrão do <input type="number">).
// Com a cultura do servidor em pt-BR, o ponto seria lido como separador de milhar (12.50 virava 1250).
// Por isso a leitura usa a cultura en-US; a exibição em pt-BR é feita nos ViewModels.
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures("en-US")
    .AddSupportedUICultures("en-US"));

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
