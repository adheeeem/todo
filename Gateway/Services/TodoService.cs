using Gateway.Requests;
using Todo.API;

namespace Gateway.Services;

public class TodoService(Todo.API.Todo.TodoClient todoClient)
{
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
}