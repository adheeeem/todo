using Gateway.Requests;
using Todo.API;
using Todo.ProtobufNet.API.Services;

namespace Gateway.Services;

public class TodoService(
    Todo.API.Todo.TodoClient todoClient,
    ITodoService pnTodoService,
    Todo.MessagePack.API.Services.ITodoServiceWithMessagePack mpTodoService)
{
    // using .proto
    public async Task<GetTodoItem> CreateTodoItem(TodoItemRequest request)
    {
        var todoItem = new TodoItem()
        {
            Name = request.Name,
            IsCompleted = request.IsCompleted
        };
        var todoItemResponse = await todoClient.CreateItemAsync(todoItem);
        return todoItemResponse;
    }

    public async Task<TodoItem> GetTodoItem(string id)
    {
        var getTodoItem = new GetTodoItem()
        {
            Id = id
        };
        var todoItem = await todoClient.GetItemAsync(getTodoItem);
        return todoItem;
    }

    // using protobuf-net
    public async Task<Todo.ProtobufNet.API.Protos.TodoItem> PnGetTodoItem(string id)
    {
        var getTodoItem = new Todo.ProtobufNet.API.Protos.GetTodoItem()
        {
            Id = id
        };
        var todoItem = await pnTodoService.GetItem(getTodoItem);
        return todoItem;
    }
    
    // using message pack & magic onion
    public async Task<Todo.MessagePack.API.Protos.TodoItem> MoGetTodoItem(string id)
    {
        var todoItem = await mpTodoService.GetItem(id);
        return todoItem;
    }
}
