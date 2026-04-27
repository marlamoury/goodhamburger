using GoodHamburger.Infrastructure;
using GoodHamburger.Application;
using GoodHamburger.Application.Discounts.Commands;
using GoodHamburger.Application.Discounts.Dtos;
using GoodHamburger.Application.Discounts.Queries;
using GoodHamburger.Application.Menu.Commands;
using GoodHamburger.Application.Menu.Dtos;
using GoodHamburger.Application.Menu.Queries;
using GoodHamburger.Application.Orders.Commands;
using GoodHamburger.Application.Orders.Dtos;
using GoodHamburger.Application.Orders.Queries;
using GoodHamburger.Domain.Common;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5238")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddGoodHamburger(builder.Configuration.GetConnectionString("SqlServer"));
builder.Services.AddGoodHamburgerApplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Evita "Failed to determine the https port for redirect" quando a API roda somente em HTTP.
// Se você subir a API em HTTPS, pode reativar o redirecionamento.
// app.UseHttpsRedirection();

app.UseExceptionHandler(exceptionApp =>
{
    exceptionApp.Run(async context =>
    {
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        var ex = feature?.Error;

        if (ex is DomainException domainEx)
        {
            // Default: regra de negócio -> 400. (404 é tratado nos endpoints quando aplicável)
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = "Erro de validação",
                Detail = domainEx.Message,
                Status = StatusCodes.Status400BadRequest
            });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Title = "Erro inesperado",
            Detail = "Ocorreu um erro inesperado.",
            Status = StatusCodes.Status500InternalServerError
        });
    });
});

app.UseCors("frontend");

app.MapGet("/menu", async (ListMenuHandler handler, CancellationToken ct) =>
{
    return Results.Ok(await handler.HandleAsync(new ListMenuQuery(), ct));
})
.WithName("GetMenu");

app.MapPut("/menu/{code}", async (string code, UpsertMenuItemRequest request, UpsertMenuItemHandler handler, CancellationToken ct) =>
{
    var item = await handler.HandleAsync(new UpsertMenuItemCommand(request with { Code = code }), ct);
    return Results.Ok(item);
})
.WithName("UpsertMenuItem");

app.MapDelete("/menu/{code}", async (string code, RemoveMenuItemHandler handler, CancellationToken ct) =>
{
    var removed = await handler.HandleAsync(new RemoveMenuItemCommand(code), ct);
    return removed
        ? Results.NoContent()
        : Results.NotFound(new ProblemDetails { Title = "Não encontrado", Detail = "Item não encontrado no cardápio.", Status = StatusCodes.Status404NotFound });
})
.WithName("RemoveMenuItem");

app.MapGet("/discount-rules", async (ListDiscountRulesHandler handler, CancellationToken ct) =>
{
    return Results.Ok(await handler.HandleAsync(new ListDiscountRulesQuery(), ct));
})
.WithName("ListDiscountRules");

app.MapPut("/discount-rules/{id:guid}", async (Guid id, UpsertDiscountRuleRequest request, UpsertDiscountRuleHandler handler, CancellationToken ct) =>
{
    var rule = await handler.HandleAsync(new UpsertDiscountRuleCommand(id, request), ct);
    return Results.Ok(rule);
})
.WithName("UpsertDiscountRule");

app.MapPost("/discount-rules", async (UpsertDiscountRuleRequest request, UpsertDiscountRuleHandler handler, CancellationToken ct) =>
{
    var rule = await handler.HandleAsync(new UpsertDiscountRuleCommand(Guid.Empty, request), ct);
    return Results.Created($"/discount-rules/{rule.Id}", rule);
})
.WithName("CreateDiscountRule");

app.MapDelete("/discount-rules/{id:guid}", async (Guid id, RemoveDiscountRuleHandler handler, CancellationToken ct) =>
{
    var removed = await handler.HandleAsync(new RemoveDiscountRuleCommand(id), ct);
    return removed
        ? Results.NoContent()
        : Results.NotFound(new ProblemDetails { Title = "Não encontrado", Detail = "Regra de desconto não encontrada.", Status = StatusCodes.Status404NotFound });
})
.WithName("RemoveDiscountRule");

app.MapGet("/orders", async (ListOrdersHandler handler, CancellationToken ct) =>
{
    var orders = await handler.HandleAsync(new ListOrdersQuery(), ct);
    return Results.Ok(orders);
})
.WithName("ListOrders");

app.MapGet("/orders/{id:guid}", async (Guid id, GetOrderByIdHandler handler, CancellationToken ct) =>
{
    try { return Results.Ok(await handler.HandleAsync(new GetOrderByIdQuery(id), ct)); }
    catch (DomainException ex) { return Results.NotFound(new ProblemDetails { Title = "Não encontrado", Detail = ex.Message, Status = StatusCodes.Status404NotFound }); }
})
.WithName("GetOrderById");

app.MapPost("/orders", async (CreateOrderRequest request, CreateOrderHandler handler, CancellationToken ct) =>
{
    var created = await handler.HandleAsync(new CreateOrderCommand(request.Items), ct);
    return Results.Created($"/orders/{created.Id}", created);
})
.WithName("CreateOrder");

app.MapPut("/orders/{id:guid}", async (Guid id, UpdateOrderRequest request, UpdateOrderHandler handler, CancellationToken ct) =>
{
    try { return Results.Ok(await handler.HandleAsync(new UpdateOrderCommand(id, request.Items), ct)); }
    catch (DomainException ex) { return Results.NotFound(new ProblemDetails { Title = "Não encontrado", Detail = ex.Message, Status = StatusCodes.Status404NotFound }); }
})
.WithName("UpdateOrder");

app.MapDelete("/orders/{id:guid}", async (Guid id, RemoveOrderHandler handler, CancellationToken ct) =>
{
    var removed = await handler.HandleAsync(new RemoveOrderCommand(id), ct);
    return removed
        ? Results.NoContent()
        : Results.NotFound(new ProblemDetails { Title = "Não encontrado", Detail = "Pedido não encontrado.", Status = StatusCodes.Status404NotFound });
})
.WithName("RemoveOrder");

app.Run();
