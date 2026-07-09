using task10;
[PluginLoad([])]
public class PluginA : ICommand
{
    public void Execute()
    {
        Console.WriteLine("PluginA");
        return;
    }
}
