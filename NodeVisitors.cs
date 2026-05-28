using System.Text;

public interface INodeVisitor
{
    void Visit(LightElementNode element);
    void Visit(LightTextNode text);
}

public class TextExtractorVisitor : INodeVisitor
{
    public StringBuilder ExtractedText { get; private set; } = new StringBuilder();

    public void Visit(LightElementNode element)
    {
        foreach (var child in element.Children)
        {
            child.Accept(this);
        }
    }

    public void Visit(LightTextNode text)
    {
        ExtractedText.Append(text.Text).Append(" ");
    }
}