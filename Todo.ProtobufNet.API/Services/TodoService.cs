using ProtoBuf.Grpc;
using Todo.ProtobufNet.API.Repositories;
using Todo.ProtobufNet.API.Protos;

namespace Todo.ProtobufNet.API.Services;

public class TodoService(TodoRepository repository) : ITodoService
{
    public async Task<TodoItem> GetItem(GetTodoItem request, CallContext context = default)
    {
        var todoItem = await repository.Get(request.Id);
        return todoItem;
    }
}
