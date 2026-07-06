using System.IO;
using System.Linq;
using CommandLib;


namespace FileSystemCommands;

public class DirectorySizeCommand : ICommand
{
    private string path;
    public DirectorySizeCommand(string path)
    {
        this.path = path;
    }
    public void Execute()
    {
        long size = 0;
        if (Directory.Exists(path)){
            
            var DirectoryInfo = new DirectoryInfo(path);
            var files = DirectoryInfo.GetFiles("*", SearchOption.AllDirectories);
            foreach (var fileInfo in files)
            {
                size += fileInfo.Length;
            }
        }
        Console.WriteLine($"Размер каталога {path} равен {size} байт");
    }
}

public class FindFilesCommand : ICommand
{
    private string path;
    private string mask;

    public FindFilesCommand(string path, string mask)
    {
        this.path = path;
        this.mask = mask;
    }
    public void Execute()
    {
        if (Directory.Exists(path))
        {
            var DirectoryInfo = new DirectoryInfo(path);
            var files = DirectoryInfo.GetFiles(mask, SearchOption.AllDirectories);
            foreach (var file in files)
            {
                Console.WriteLine($"{file}\n");
            }

        }
    }

}
