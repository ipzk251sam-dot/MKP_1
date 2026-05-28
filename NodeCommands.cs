using System;

public interface ICommand
{
    void Execute();
    void Undo();
}

public class AddNodeCommand : ICommand
{
    private LightElementNode _parent;
    private LightNode _child;

    public AddNodeCommand(LightElementNode parent, LightNode child)
    {
        _parent = parent;
        _child = child;
    }

    public void Execute()
    {
        _parent.Children.Add(_child);
        Console.WriteLine($"[Command] Додано вузол до <{_parent.TagName}>");
    }

    public void Undo()
    {
        _parent.Children.Remove(_child);
        Console.WriteLine($"[Command] Видалено вузол з <{_parent.TagName}>");
    }
}