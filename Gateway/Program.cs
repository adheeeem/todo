using Gateway.Requests;
using Grpc.Net.Client;
using ProtoBuf.Grpc.ClientFactory;
using Todo.ProtobufNet.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// with .proto file
builder.Services.AddGrpcClient<Todo.API.Todo.TodoClient>(o => o.Address = new Uri("http://localhost:5069"));
builder.Services.AddScoped<Gateway.Services.TodoService>();

// with protobuf-net
builder.Services.AddCodeFirstGrpcClient<ITodoService>(options =>
{
    options.Address = new Uri("http://localhost:5214");
});

// magic onion
builder.Services.AddSingleton(provider =>
{
    var channel = GrpcChannel.ForAddress("http://localhost:5226");
    return MagicOnion.Client.MagicOnionClient.Create<Todo.MessagePack.API.Services.ITodoServiceWithMessagePack>(channel);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/todo",
        (TodoItemRequest request, Gateway.Services.TodoService todoService) => todoService.CreateTodoItem(request))
    .WithName("Create todo with .proto");

app.MapGet("/todo/{id}", (string id, Gateway.Services.TodoService todoService) => todoService.GetTodoItem(id))
    .WithName("Get todo with .proto");

app.MapGet("/pn-todo/{id}", (string id, Gateway.Services.TodoService todoService) => todoService.PnGetTodoItem(id))
        .WithName("Get todo with protobuf-net");

app.MapGet("/mp-todo/{id}", (string id, Gateway.Services.TodoService todoService) => todoService.MoGetTodoItem(id))
    .WithName("Get todo with message pack & magic onion");
app.Run();
