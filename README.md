# Stockroom Inventory API

An inventory backend focused on stock movement and business rules rather than ordinary CRUD alone.

**Stack:** C#, .NET 8, ASP.NET Core, EF Core, SQLite, Swagger.

## Run
```bash
cd Stockroom.Api
dotnet restore
dotnet run
```
Open `/swagger`. The database `stockroom.db` is created on first launch.

## Endpoints
- `GET /api/products` — list products
- `GET /api/products?lowStock=true` — products at or below reorder level
- `POST /api/products` — create product
- `POST /api/products/{id}/stock-in` — receive stock
- `POST /api/products/{id}/stock-out` — issue stock
- `GET /api/products/{id}/movements` — transaction history

Example product JSON:
```json
{"sku":"KEY-100","name":"Wireless Keyboard","category":"Peripherals","unitPrice":599.00,"openingQuantity":20,"reorderLevel":5}
```
Example stock adjustment:
```json
{"quantity":3,"note":"Issued to support team"}
```

## Concepts demonstrated
Inventory business rules, transaction history, relational modelling, validation, dependency injection and meaningful HTTP responses.

**Future improvements:** add authentication, pagination, concurrency handling, tests and EF Core migrations.
