using Grpc.Core;
using Todo.API.Repositories;

namespace Todo.API.Services;

public class TodoService(TodoRepository repository) : Todo.TodoBase
{
   public override async Task<GetTodoItem> CreateItem(TodoItem request, ServerCallContext context)
   {
      var id = await repository.Create(request);
      return new GetTodoItem() { Id = id};
   }

   public override async Task<TodoItem> GetItem(GetTodoItem request, ServerCallContext context)
   {
      var response = await repository.Get(request.Id);
      if (response == null)
         throw new RpcException(new Status(StatusCode.NotFound, "Todo item not found"));
      return response;
   }
}