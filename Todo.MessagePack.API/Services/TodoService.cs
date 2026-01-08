using MagicOnion;
using MagicOnion.Server;
using Todo.MessagePack.API.Protos;
using Todo.MessagePack.API.Repositories;

namespace Todo.MessagePack.API.Services;

public class TodoService(TodoRepository repository)
    : ServiceBase<ITodoServiceWithMessagePack>, ITodoServiceWithMessagePack
{
    public async UnaryResult<TodoItem> GetItem(string id)
    {
        var todoItem = await repository.Get(id);
        if (todoItem == null)
            throw new InvalidOperationException("Todo item not found");
        return todoItem;
    }
}