public interface INodeState
{
    string GetHtmlModifier();
}

public class VisibleState : INodeState
{
    public string GetHtmlModifier() => ""; // Без змін
}

public class HiddenState : INodeState
{
    public string GetHtmlModifier() => " style=\"display:none;\""; // Додаємо стиль приховування
}