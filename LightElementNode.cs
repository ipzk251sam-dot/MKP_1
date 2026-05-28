using System;
using System.Collections.Generic;
using System.Text;

public class LightElementNode : LightNode
{
    public string TagName { get; set; }
    public string DisplayType { get; set; }
    public string ClosingType { get; set; }
    public List<string> CssClasses { get; set; } = new List<string>();
    public List<LightNode> Children { get; set; } = new List<LightNode>();

    // Стан елемента (State)
    public INodeState State { get; set; } = new VisibleState();

    public LightElementNode(string tagName, string displayType, string closingType)
    {
        TagName = tagName;
        DisplayType = displayType;
        ClosingType = closingType;
    }

    public void Add(LightNode node) => Children.Add(node);

    protected override void OnRenderStart()
    {
        Console.WriteLine($"[Hook] Початок рендеру: <{TagName}>");
    }

    public override string InnerHTML()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var child in Children)
        {
            sb.Append(child.Render()); // Викликаємо Render замість OuterHTML для підтримки хуків
        }
        return sb.ToString();
    }

    public override string OuterHTML()
    {
        string classes = CssClasses.Count > 0 ? $" class=\"{string.Join(" ", CssClasses)}\"" : "";
        string stateModifier = State.GetHtmlModifier(); 
        
        string openTag = $"<{TagName}{classes}{stateModifier}>";

        if (ClosingType == "single") return openTag;
        return $"{openTag}{InnerHTML()}</{TagName}>";
    }

    public override void Accept(INodeVisitor visitor) => visitor.Visit(this);

    // --- Патерн Ітератор (Iterator) ---

    // Обхід в глибину (DFS)
    public IEnumerable<LightNode> GetDepthFirstIterator()
    {
        Stack<LightNode> stack = new Stack<LightNode>();
        stack.Push(this);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            yield return current;

            if (current is LightElementNode el)
            {
                for (int i = el.Children.Count - 1; i >= 0; i--)
                {
                    stack.Push(el.Children[i]);
                }
            }
        }
    }

    // Обхід в ширину (BFS)
    public IEnumerable<LightNode> GetBreadthFirstIterator()
    {
        Queue<LightNode> queue = new Queue<LightNode>();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            if (current is LightElementNode el)
            {
                foreach (var child in el.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }
    }
}