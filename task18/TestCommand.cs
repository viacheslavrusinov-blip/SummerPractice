
namespace task17;

public class TestCommand(int id) : ILongCommand
{
    private int _counter = 0;
    public bool IsCompleted => _counter >= 3;

    public void Execute()
    {
        if (!IsCompleted)
        {
            Console.WriteLine($"Поток {id} вызов {++_counter}");
        }
    }
}