public class LightTextNode : LightNode
{
    private string _text;
    
    public string Text => _text;

    public LightTextNode(string text)
    {
        _text = text;
    }

    public override string OuterHTML() => _text;
    public override string InnerHTML() => _text;

    // Підтримка патерну Відвідувач
    public override void Accept(INodeVisitor visitor) => visitor.Visit(this);
}