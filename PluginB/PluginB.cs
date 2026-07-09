using task10;
[PluginLoad(["PluginA"])]
public class PluginB : ICommand
{
    public void Execute()
    {
        Console.WriteLine("PluginB");
        return;
    }
}
