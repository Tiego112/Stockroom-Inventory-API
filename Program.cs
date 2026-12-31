using Microsoft.EntityFrameworkCore;
using Stockroom.Api.Contracts;
using Stockroom.Api.Data;
using Stockroom.Api.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<StockroomDbContext>(o => o.UseSqlite("Data Source=stockroom.db"));
builder.Services.AddScoped<InventoryService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StockroomDbContext>();
    await db.Database.EnsureCreatedAsync();
}
app.UseSwagger();
app.UseSwaggerUI();

var api = app.MapGroup("/api").WithTags("Stockroom");
api.MapGet("/products", async (bool? lowStock, InventoryService s, CancellationToken ct) =>
    Results.Ok(await s.GetProductsAsync(lowStock ?? false, ct)));
api.MapPost("/products", async (CreateProductRequest request, InventoryService s, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Sku) || string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Category))
        return Results.BadRequest(new { message = "SKU, name and category are required." });
    try {
        var product = await s.CreateAsync(request, ct);
        return Results.Created($"/api/products/{product.Id}", product);
    } catch (ArgumentOutOfRangeException ex) {
        return Results.BadRequest(new { message = ex.Message });
    } catch (DbUpdateException) {
        return Results.Conflict(new { message = "SKU already exists." });
    }
});
api.MapPost("/products/{id:int}/stock-in", async (int id, AdjustStockRequest request, InventoryService s, CancellationToken ct) =>
{
    try { return await s.AdjustAsync(id, true, request, ct) ? Results.Ok(new { message = "Stock received." }) : Results.NotFound(); }
    catch (ArgumentOutOfRangeException ex) { return Results.BadRequest(new { message = ex.Message }); }
});
api.MapPost("/products/{id:int}/stock-out", async (int id, AdjustStockRequest request, InventoryService s, CancellationToken ct) =>
{
    try { return await s.AdjustAsync(id, false, request, ct) ? Results.Ok(new { message = "Stock issued." }) : Results.NotFound(); }
    catch (ArgumentOutOfRangeException ex) { return Results.BadRequest(new { message = ex.Message }); }
    catch (InvalidOperationException ex) { return Results.Conflict(new { message = ex.Message }); }
});
api.MapGet("/products/{id:int}/movements", async (int id, InventoryService s, CancellationToken ct) =>
    Results.Ok(await s.HistoryAsync(id, ct)));
app.Run();
