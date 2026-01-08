using MagicOnion;
using Todo.MessagePack.API.Protos;

namespace Todo.MessagePack.API.Services;

public interface ITodoServiceWithMessagePack : IService<ITodoServiceWithMessagePack>
{
    UnaryResult<TodoItem> GetItem(string id);
}
