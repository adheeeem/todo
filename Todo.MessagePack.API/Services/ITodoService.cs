using MagicOnion;
using Todo.MessagePack.API.Protos;

namespace Todo.MessagePack.API.Services;

public interface ITodoService : IService<ITodoService>
{
    UnaryResult<TodoItem> GetItem(string id);
}
