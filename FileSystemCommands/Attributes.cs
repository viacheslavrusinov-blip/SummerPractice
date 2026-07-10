using System;
using System.Reflection;


[System.AttributeUsage(System.AttributeTargets.All, Inherited = false, AllowMultiple = true)]
public sealed class DisplayNameAttribute : System.Attribute
{
    public string DisplayName;
    public DisplayNameAttribute(string DisplayName)
    {
        this.DisplayName = DisplayName;
    }
    
    
    
}

[System.AttributeUsage(System.AttributeTargets.All, Inherited = false, AllowMultiple = true)]
public sealed class  VersionAttribute : System.Attribute
{
    public VersionAttribute(int Major, int Minor)
    {
        this.Major = Major;
        this.Minor = Minor;
    }
    public int Major;
    public int Minor;

}