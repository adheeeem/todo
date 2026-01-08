using System.Text.Json;
using StackExchange.Redis;
using Todo.MessagePack.API.Protos;

namespace Todo.MessagePack.API.Repositories;

public class TodoRepository(IConnectionMultiplexer redis)
{
    private readonly IDatabase _database = redis.GetDatabase();
    private const string Prefix = "todoItem";

    public async Task<string> Create(TodoItem item)
    {
        item.Id = Guid.NewGuid().ToString();
        await _database.StringSetAsync($"{Prefix}:{item.Id}", JsonSerializer.Serialize(item));
        return item.Id;
    }

    public async Task<TodoItem?> Get(string id)
    {
        var todoItemString = await _database.StringGetAsync($"{Prefix}:{id}");

        if (todoItemString.IsNullOrEmpty)
            return null;

        var todoItem = JsonSerializer.Deserialize<TodoItem>((string)todoItemString!,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return todoItem;
    }
}
