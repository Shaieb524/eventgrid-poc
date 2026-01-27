using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(sp =>
{
    var config = builder.Configuration.GetSection("EventGrid");
    var endpoint = new Uri(config["TopicEndpoint"]!);
    var key = new AzureKeyCredential(config["TopicKey"]!);
    return new EventGridPublisherClient(endpoint, key);
});

var app = builder.Build();

app.MapPost("/orders", (CreateOrderRequest request) =>
{
    var orderId = Guid.NewGuid();
    
    // TODO: Publish OrderCreated event to Event Grid
    
    return Results.Created($"/orders/{orderId}", new 
    { 
        Id = orderId, 
        request.CustomerName, 
        request.Amount 
    });
});

app.MapPost("/orders/{id}/ship", (Guid id) =>
{
    // TODO: Publish OrderShipped event to Event Grid
    
    return Results.Ok(new 
    { 
        Id = id, 
        Status = "Shipped" 
    });
});

app.Run();

public record CreateOrderRequest(string CustomerName, decimal Amount);