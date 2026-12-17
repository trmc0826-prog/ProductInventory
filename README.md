# ProductInventory API

Et REST-API laget med ASP.NET Core Minimal API for administrasjon av produkter i et elektronikkvarehus.

API-et bruker et repository som lagrer produkter i minnet. Produktene tilbakestilles til startdata når API-et startes på nytt.

## Produktmodell

| Felt | C#-type | Regel |
| --- | --- | --- |
| `Id` | `int` | Unik ID opprettet av API-et |
| `Name` | `string` | Påkrevd, maks 100 tegn, trimmes |
| `Category` | `string` | Påkrevd, maks 50 tegn, trimmes |
| `Price` | `decimal` | Større enn 0 |
| `StockQuantity` | `int` | Påkrevd, 0 eller høyere |

`Name` og `Category` kan ikke være tomme eller bare inneholde mellomrom.
Klienten oppgir ikke `Id`; repositoriet oppretter den.

## Endepunkter

| Metode | Rute | Beskrivelse | Filter | Statuskoder |
| --- | --- | --- | --- | --- |
| GET | `/` | Viser API-informasjon | - | 200 |
| GET | `/products` | Henter alle produkter | category, inStock | 200, 400 |
| GET | `/products/{id:int}` | Henter ett produkt | - | 200, 404 |
| POST | `/products` | Oppretter produkt | - | 201, 400 |
| PUT | `/products/{id:int}` | Erstatter redigerbare felt | - | 200, 400, 404 |
| PATCH | `/products/{id:int}` | Endrer lagerantall | - | 200, 400, 404 |
| DELETE | `/products/{id:int}` | Sletter produkt | - | 204, 404 |

### Filtre for GET /products

- `category` — viser produkter i den angitte kategorien.
- `inStock=true` — viser produkter med lagerantall større enn 0.
- `inStock=false` — viser produkter med lagerantall lik 0.

Filtrene kan brukes samtidig. Ugyldige filterverdier gir `400 Bad Request`.

## Prosjektstruktur

- `Models` — inneholder produktmodellen.
- `DTOs` — inneholder data som mottas fra klienten.
- `Repositories` — håndterer lagring, henting, oppdatering og sletting.
- `Program.cs` — inneholder oppsett, endepunkter og validering.

Repositoriet bruker `lock` for trådsikkerhet og `Clone` for å beskytte originaldata. Det registreres med `AddSingleton` slik at alle forespørsler bruker samme instans.

## JSON-eksempler

### POST /products

```json
{
  "name": "iPhone 17",
  "category": "Mobile",
  "price": 10999,
  "stockQuantity": 8
}
```

### PUT /products/4

```json
{
  "name": "Logitech G502 X",
  "category": "Accessories",
  "price": 899,
  "stockQuantity": 12
}
```

### PATCH /products/1

```json
{
  "stockQuantity": 15
}
```

## Starte prosjektet

Krever .NET 10.

```bash
dotnet build
dotnet run --project ProductInventory.Api
```

## Test av API

Åpne en ny terminal mens API-et kjører.

```bash

# Henter alle produkter
curl -i http://localhost:5100/products

# Filtrerer på kategori og lagerstatus
curl -i "http://localhost:5100/products?category=Gaming&inStock=true"

# Henter produkt med ID 1
curl -i http://localhost:5100/products/1

# Oppretter nytt produkt - 201 Created
curl -i -X POST http://localhost:5100/products \
  -H "Content-Type: application/json" \
  -d '{"name":"iPhone 17","category":"Mobile","price":10999,"stockQuantity":8}'

# Erstatter eksisterende produkt
curl -i -X PUT http://localhost:5100/products/4 \
  -H "Content-Type: application/json" \
  -d '{"name":"Logitech G502 X","category":"Accessories","price":899,"stockQuantity":12}'

# Endrer kun lagerantall
curl -i -X PATCH http://localhost:5100/products/1 \
  -H "Content-Type: application/json" \
  -d '{"stockQuantity":15}'

# Sletter produkt - 204 No Content
curl -i -X DELETE http://localhost:5100/products/2
```


### Test av feiltilfeller

```bash
# Ugyldig filter - 400 Bad Request
curl -i "http://localhost:5100/products?inStock=abc"

# Manglende lagerantall - 400 Bad Request
curl -i -X POST http://localhost:5100/products \
  -H "Content-Type: application/json" \
  -d '{"name":"iPhone 17","category":"Mobile","price":10999}'

# Produkt finnes ikke - 404 Not Found
curl -i http://localhost:5100/products/999

# Ugyldig ID - 404 Not Found
curl -i http://localhost:5100/products/abc
```

Alle 400- og 404-feilmeldinger returneres som JSON.

Eksempel:

```json
{
  "error": "Fant ikke produktet."
}
```