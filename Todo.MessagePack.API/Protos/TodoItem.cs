using MessagePack;
namespace Todo.MessagePack.API.Protos;

[MessagePackObject]
public class TodoItem
{
    [Key(0)]
    public string Id { get; set; } = string.Empty;
    [Key(1)]
    public string Name { get; set; } = string.Empty;
    [Key(2)]
    public bool IsCompleted { get; set; }
}
