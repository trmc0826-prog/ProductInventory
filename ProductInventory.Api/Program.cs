using ProductInventory.Api.Repositories;
using ProductInventory.Api.Models;
using ProductInventory.Api.DTOs;

// Oppsett av API og repository
var builder = WebApplication.CreateBuilder(args);
// Registrerer repository - bruker samme instans så lenge API-et kjører. 

// AddSingleton forteller .NET å lage en instanse av en klasse å bruke den ved requests
builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// Hindrer at ugyldige forespørsler returnerer detaljerte feilmeldinger.
builder.Services.Configure<Microsoft.AspNetCore.Routing.RouteHandlerOptions>(options =>
{
    options.ThrowOnBadRequest = false;
});

var app = builder.Build();

// Returnerer JSON-feilmelding for 400 og 404 svar som mangler innhold.
app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;

    if (response.StatusCode == 400)
    {
        await response.WriteAsJsonAsync(new { error = "Ugyldig forespørsel." });
    }
    else if (response.StatusCode == 404)
    {
        await response.WriteAsJsonAsync(new { error = "Fant ikke ressursen." });
    }
});

// GET forespørsel - viser informasjon om API-et og tilgjengelige endepunkter.
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        name = "ProductInventory API",
        description = "API for administrasjon av produkter og lagerbeholdning.",
        endpoints = new[]
        {
            "GET /",
            "GET /products",
            "GET /products/{id}",
            "POST /products",
            "PUT /products/{id}",
            "PATCH /products/{id}",
            "DELETE /products/{id}"
        }
    });
});

//GET forespørsel - henter produkter fra repository - valgfrie filtre på kategori og lagerstatus - returnerer JSON.
app.MapGet("/products", async (IProductRepository repository, string? category, string? inStock) =>
{
    var products = await repository.GetAllAsync();

    if (category != null)
    {
        // Fjerner unødvendige mellomrom.
        category = category.Trim();

        // Sjekker om kategorien er tom eller for lang.
        if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
        {
            return Results.BadRequest(new { error = "Kategori må inneholde mellom 1 og 50 tegn." });
        }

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

    if (inStock != null)
    {
        // Sjekker om inStock er true eller false.
        if (!bool.TryParse(inStock, out bool hasStock))
        {
            return Results.BadRequest(new { error = "inStock må være true eller false." });
        }

        List<Product> filtered = new();

        foreach (Product product in products)
        {
            // Sjekker om produktet er på lager.
            bool productInStock = product.StockQuantity > 0;

            if (productInStock == hasStock)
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

// POST forespørsel - validerer produktdata - oppretter og lagrer nytt produkt.
app.MapPost("/products", async (CreateProductRequest request, IProductRepository repository) =>
{
    var error = ValidateProduct(request.Name, request.Category, request.Price, request.StockQuantity);

    if (error != null)
    {
        return Results.BadRequest(new { error });
    }

    Product product = new()
    {
        Name = request.Name.Trim(),
        Category = request.Category.Trim(),
        Price = request.Price,
        StockQuantity = request.StockQuantity.GetValueOrDefault()
    };

    var created = await repository.CreateAsync(product);

    return Results.Created($"/products/{created.Id}", created);
});

// PUT forespørsel - validerer produktdata - erstatter eksisterende produkt og beholder ID.
app.MapPut("/products/{id:int}", async (int id, UpdateProductRequest request, IProductRepository repository) =>
{
    var error = ValidateProduct(request.Name, request.Category, request.Price, request.StockQuantity);

    if (error != null)
    {
        return Results.BadRequest(new { error });
    }

    Product product = new()
    {
        Name = request.Name.Trim(),
        Category = request.Category.Trim(),
        Price = request.Price,
        StockQuantity = request.StockQuantity.GetValueOrDefault()
    };

    var updated = await repository.UpdateAsync(id, product);

    if (updated == null)
    {
        return Results.NotFound(new { error = "Fant ikke produktet." });
    }

    return Results.Ok(updated);
});

// PATCH forespørsel - validerer lagerantall - oppdaterer kun dette feltet.
app.MapPatch("/products/{id:int}", async (int id, PatchProductRequest request, IProductRepository repository) =>
{
    if (request.StockQuantity == null || request.StockQuantity < 0)
    {
        return Results.BadRequest(new { error = "Lagerantall må oppgis og være 0 eller høyere." });
    }

    var updated = await repository.PatchStockQuantityAsync(id, request.StockQuantity.GetValueOrDefault());

    if (updated == null)
    {
        return Results.NotFound(new { error = "Fant ikke produktet." });
    }

    return Results.Ok(updated);
});

// DELETE forespørsel - sletter produkt via ID - returnerer 404 hvis produktet ikke finnes.
app.MapDelete("/products/{id:int}", async (int id, IProductRepository repository) =>
{
    bool deleted = await repository.DeleteAsync(id);

    if (!deleted)
    {
        return Results.NotFound(new { error = "Fant ikke produktet." });
    }

    return Results.NoContent();
});

// Starter API-et
app.Run();

// Validerer produktdata - returnerer feilmelding eller null hvis alt er gyldig.
static string? ValidateProduct(string? name, string? category, decimal price, int? stockQuantity)
{
    if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
    {
        return "Produktnavn må inneholde mellom 1 og 100 tegn.";
    }

    if (string.IsNullOrWhiteSpace(category) || category.Trim().Length > 50)
    {
        return "Kategori må inneholde mellom 1 og 50 tegn.";
    }

    if (price <= 0)
    {
        return "Pris må være større enn 0.";
    }

    if (stockQuantity == null || stockQuantity < 0)
    {
        return "Lagerantall må oppgis og være 0 eller høyere.";
    }

    return null;
}