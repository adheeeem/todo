using ProtoBuf;
namespace Todo.ProtobufNet.API.Protos;

[ProtoContract]
public class GetTodoItem
{
    [ProtoMember(1)]
    public string Id { get; set; } = string.Empty;
}
