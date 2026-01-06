using Gateway.Requests;
using Gateway.Services;
using Todo.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddGrpcClient<Greeter.GreeterClient>(o => o.Address = new Uri("http://localhost:5069"));
builder.Services.AddGrpcClient<Todo.API.Todo.TodoClient>(o => o.Address = new Uri("http://localhost:5069"));
builder.Services.AddScoped<Gateway.Services.TodoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/hello", (TodoService todoService) => { todoService.Temp(); })
    .WithName("Hello");

app.MapPost("/todo",
        (TodoItemRequest request, TodoService todoService) => todoService.CreateTodoItem(request))
    .WithName("Create todo");

app.MapGet("/todo/{id}", (string id, TodoService todoService) => todoService.GetTodoItem(id))
    .WithName("Get todo");
app.Run();