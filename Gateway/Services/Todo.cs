using Todo.API;

namespace Gateway.Services;

public class Todo(Greeter.GreeterClient greeterClient)
{
    public string Temp()
    {
        var foo = greeterClient.SayHello(new HelloRequest() {Name = "Panda"});
        return foo.Message;
    }
}