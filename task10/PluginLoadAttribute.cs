namespace task10;

[System.AttributeUsage(System.AttributeTargets.All, Inherited = false, AllowMultiple = true)]
public sealed class PluginLoadAttribute : System.Attribute
{
    public string[] Dependencies {get; private set;}
    public PluginLoadAttribute(string[] Dependencies)
    {
        this.Dependencies = Dependencies;
    }    
}