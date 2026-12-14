## Produktmodell

| Felt            | C#-type   | Regel                           |
| --------------- | --------- | ------------------------------- |
| `Id`            | `int`     | Unik ID opprettet av API-et     |
| `Name`          | `string`  | Påkrevd, maks 100 tegn, trimmes |
| `Category`      | `string`  | Påkrevd, maks 50 tegn, trimmes  |
| `Price`         | `decimal` | Større enn 0                    |
| `StockQuantity` | `int`     | 0 eller høyere                  |

`Name` og `Category` kan ikke være tomme eller bare inneholde mellomrom.
Klienten oppgir ikke `Id`; repositoriet oppretter den.

## Endepunkter

- **`GET /`** — Viser API-navn, beskrivelse og tilgjengelige endepunkter. `200 OK`
- **`GET /products`** — Viser alle produkter, med valgfrie filtre. `200 OK`, `400 Bad Request`
- **`GET /products/{id:int}`** — Viser ett produkt. `200 OK`, `404 Not Found`
- **`POST /products`** — Oppretter et produkt med ny ID og returnerer en `Location`-header. `201 Created`, `400 Bad Request`
- **`PUT /products/{id:int}`** — Erstatter alle redigerbare felt og beholder ID-en. `200 OK`, `400 Bad Request`, `404 Not Found`
- **`PATCH /products/{id:int}`** — Endrer kun `StockQuantity`. `200 OK`, `400 Bad Request`, `404 Not Found`
- **`DELETE /products/{id:int}`** — Sletter et produkt. `204 No Content`, `404 Not Found`

### Filtre for `GET /products`

- `category` — viser produkter i den angitte kategorien.
- `inStock=true` — viser produkter med `StockQuantity` større enn 0.
- `inStock=false` — viser produkter med `StockQuantity` lik 0.

Filtrene kan brukes samtidig. Ugyldige filterverdier gir `400 Bad Request`.

## JSON-eksempler

### POST `/products`

```json
{
  "name": "Fiskestang",
  "category": "Fiskeutstyr",
  "price": 799,
  "stockQuantity": 5
}
```

### PUT `/products/1`

```json
{
  "name": "Fiskestang 240 cm",
  "category": "Fiskeutstyr",
  "price": 899,
  "stockQuantity": 3
}
```

### PATCH `/products/1`

```json
{
  "stockQuantity": 8
}
```
