var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/who", () =>
{
    return "Андрій ІГНАТЮК";
})
.WithName("GetWho")
.WithOpenApi();

app.MapGet("/time", () =>
{
    return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
})
.WithName("GetTime")
.WithOpenApi();

app.Run();

