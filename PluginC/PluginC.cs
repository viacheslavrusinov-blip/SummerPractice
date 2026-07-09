using task10;
[PluginLoad(["PluginA", "PluginB"])]
public class PluginC : ICommand
{
    public void Execute()
    {
        Console.WriteLine("PluginC");
        return;
    }
}
