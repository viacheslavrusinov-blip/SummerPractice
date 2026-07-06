using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using CommandLib;



namespace FileSystemCommands;

[DisplayName("Размер директории")]
[Version(1, 0)]
public class DirectorySizeCommand : ICommand
{
    private string path;
    [DisplayName("Конструктор")]
    public DirectorySizeCommand(string path)
    {
        this.path = path;
    }
    [DisplayName("Метод вычисления размера директории")]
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

[DisplayName("Счетчик файлов, удовлетворяющим заданной маске в диерктории")]
[Version(1, 0)]
public class FindFilesCommand : ICommand
{
    private string path;
    private string mask;
    [DisplayName("Конструктор")]
    public FindFilesCommand(string path, string mask)
    {
        this.path = path;
        this.mask = mask;
    }
    [DisplayName("Метод вычисления количество файлов, удовлетворяющих заданной маске в директории")]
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
