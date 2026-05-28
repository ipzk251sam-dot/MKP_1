using System;

public abstract class LightNode
{
    // Шаблонний метод (Template Method)
    public string Render()
    {
        OnRenderStart();
        string html = OuterHTML();
        OnRenderEnd();
        return html;
    }

    // Хуки життєвого циклу
    protected virtual void OnRenderStart() { }
    protected virtual void OnRenderEnd() { }

    public abstract string OuterHTML();
    public abstract string InnerHTML();
    
    // Метод для патерну Відвідувач (Visitor)
    public abstract void Accept(INodeVisitor visitor);
}