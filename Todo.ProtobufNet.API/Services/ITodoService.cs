using ProtoBuf.Grpc;
using ProtoBuf;
using ProtoBuf.Grpc.Configuration;
using Todo.ProtobufNet.API.Protos;

namespace Todo.ProtobufNet.API.Services;

[Service]
public interface ITodoService
{
    Task<TodoItem> GetItem(GetTodoItem request, CallContext context = default);
}
