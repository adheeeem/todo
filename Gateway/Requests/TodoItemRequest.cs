namespace Gateway.Requests;

public class TodoItemRequest
{
    public string Name { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}