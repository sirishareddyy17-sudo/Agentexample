//using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// Agent 1: Order Agent
static string OrderAgent(int orderId)
{
    return orderId switch
    {
        101 => "Order 101 is Shipped",
        102 => "Order 102 is Processing",
        103 => "Order 103 is Delivered",
        _ => "Order not found"
    };
}

// Agent 2: Product Agent
static string ProductAgent(string productName)
{
    Dictionary<string, int> products = new()
    {
        { "Laptop", 55000 },
        { "Mobile", 25000 },
        { "Tablet", 30000 }
    };

    if (products.TryGetValue(productName, out int price))
    {
        return $"{productName} price is Rs. {price}";
    }

    return "Product not found";
}

// Main Agent
app.MapPost("/ask", (UserRequest request) =>
{
    string result;

    if (request.Question.Contains("order",
        StringComparison.OrdinalIgnoreCase))
    {
        result = OrderAgent(request.OrderId);
    }
    else if (request.Question.Contains("price",
        StringComparison.OrdinalIgnoreCase))
    {
        result = ProductAgent(request.ProductName);
    }
    else
    {
        result = "Please ask about order status or product price.";
    }

    return Results.Ok(new { Answer = result });
});


app.UseSwagger();
app.UseSwaggerUI();
app.Run();


public record UserRequest(
    string Question,
    int OrderId,
    string ProductName
);


