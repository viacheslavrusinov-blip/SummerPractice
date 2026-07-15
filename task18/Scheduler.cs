namespace task17;
public class Scheduler : IScheduler
{
    private readonly Queue<ICommand> _queue = new Queue<ICommand>();
    public bool HasCommand()
    {
        return _queue.Count > 0;
    }

    public ICommand? Select()
    {
        if (_queue.Count == 0)
        {
            return null;
        }
        else
        {
           return _queue.Dequeue();
        }
    }
    public void Add(ICommand command)
    {
        _queue.Enqueue(command);
    }
}