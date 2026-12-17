using ProductInventory.Api.Repositories;
using ProductInventory.Api.Models;

// Oppsett av API og repository
var builder = WebApplication.CreateBuilder(args);
// Registrerer repository - bruker samme instans så lenge API-et kjører. 

// AddSingleton forteller .NET å lage en instanse av en klasse å bruke den ved requests
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();
var app = builder.Build();

// MapGet definnerer endepunkt for HTTP GET request. / root adresse for API.
app.MapGet("/", () => "Hello World!");

// GET forespørsel - henter alle produkter fra repository - valgfritt filter på kategori - returnerer listen som JSON.
app.MapGet("/products", async (IProductRepository repository, string? category) =>
{
    var products = await repository.GetAllAsync();

    if (category != null)
    {
        List<Product> filtered = new();

        foreach (Product product in products)
        {
            if (category == product.Category)
            {
                filtered.Add(product);
            }
        }
        products = filtered;
    }

    return Results.Ok(products);
});

// GET forespørsel - henter produkt via ID (int) - async - bruker repository for å hente produktet.
app.MapGet("/products/{id:int}", async (int id, IProductRepository repository) =>
{
    var product = await repository.GetByIdAsync(id);

    if (product == null)
    {
        return Results.NotFound(new { error = "Fant ikke produktet." });
    }
    return Results.Ok(product);

});

// Starter API-et
app.Run();