using MessagePack;

namespace Todo.MessagePack.API.Protos;

[MessagePackObject]
public class GetTodoItem
{
    [Key(0)]
    public string Id { get; set; } = string.Empty;
}
