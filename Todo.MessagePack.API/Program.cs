using StackExchange.Redis;
using Todo.MessagePack.API.Repositories;
using Todo.MessagePack.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMagicOnion();
builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect("localhost:6379"));
builder.Services.AddScoped<TodoRepository>();
builder.Services.AddScoped<ITodoServiceWithMessagePack, TodoService>();

var app = builder.Build();
app.MapMagicOnionService();
// Configure the HTTP request pipeline.
app.MapGet("/",
    () =>
        "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();