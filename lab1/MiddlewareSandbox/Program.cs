var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int requestCount = 0;
const string ValidApiKey = "my-secret-key";

app.Use(async (context, next) =>
{
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Метод: {context.Request.Method}, Шлях: {context.Request.Path}");
    await next.Invoke();
});

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey) || extractedApiKey != ValidApiKey)
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("403 Forbidden: Invalid or missing X-API-KEY");
        return; 
    }
    
    await next.Invoke(); 
});

app.Use(async (context, next) =>
{
    if (context.Request.Query.ContainsKey("custom"))
    {
        await context.Response.WriteAsync("You've hit a custom middleware!");
        return; 
    }
    
    await next.Invoke();
});

app.Run(async (context) =>
{
    requestCount++;
    await context.Response.WriteAsync($"The amount of processed requests is {requestCount}.");
});

app.Run();
