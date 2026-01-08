using ProtoBuf;
namespace Todo.ProtobufNet.API.Protos;

[ProtoContract]
public class TodoItem
{
    [ProtoMember(1)]
    public string Id { get; set; } = string.Empty;
    [ProtoMember(2)]
    public string Name { get; set; } = string.Empty;
    [ProtoMember(3)]
    public bool IsCompleted { get; set; }
}
