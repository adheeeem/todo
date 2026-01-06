using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using StackExchange.Redis;
using Todo.API.Repositories;

namespace Todo.API.Services;

public class TodoService(ILogger<TodoService> logger, TodoRepository repository) : Todo.TodoBase
{
   public override async Task<Empty> CreateItem(TodoItem request, ServerCallContext context)
   {
      await repository.Create(request);
      return new Empty();
   }

   public override async Task<TodoItem> GetItem(GetTodoItem request, ServerCallContext context)
   {
      var response = await repository.Get(request.Id);
      return response;
   }
}