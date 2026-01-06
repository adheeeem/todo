using Gateway.Requests;
using Todo.API;

namespace Gateway.Services;

public class TodoService(Greeter.GreeterClient greeterClient, Todo.API.Todo.TodoClient todoClient)
{
    public string Temp()
    {
        var foo = greeterClient.SayHello(new HelloRequest() { Name = "Panda" });
        return foo.Message;
    }

    public async Task CreateTodoItem(TodoItemRequest request)
    {
        var todoItem = new TodoItem()
        {
            Name = request.Name,
            IsCompleted = request.IsCompleted
        };
        await todoClient.CreateItemAsync(todoItem);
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
}