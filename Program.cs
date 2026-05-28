using System;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Створення базових елементів
        var body = new LightElementNode("body", "block", "paired");
        var div = new LightElementNode("div", "block", "paired");
        var span = new LightElementNode("span", "inline", "paired");
        var text1 = new LightTextNode("Привіт, ");
        var text2 = new LightTextNode("світ!");

        // 1. Тестування Команди (Command)
        var addSpanCmd = new AddNodeCommand(div, span);
        addSpanCmd.Execute(); 
        
        var addText1Cmd = new AddNodeCommand(span, text1);
        addText1Cmd.Execute(); 
        
        var addText2Cmd = new AddNodeCommand(div, text2);
        addText2Cmd.Execute(); 
        
        var addDivCmd = new AddNodeCommand(body, div);
        addDivCmd.Execute(); 

        Console.WriteLine("\n--- HTML після команд ---");
        // 2. Тестування Шаблонного методу (Template Method)
        Console.WriteLine(body.Render());

        Console.WriteLine("\n--- Тестування Стейту (State) ---");
        // 3. Змінюємо стан span на прихований
        span.State = new HiddenState();
        Console.WriteLine(body.Render());

        Console.WriteLine("\n--- Тестування Ітератора (Iterator) - BFS ---");
        // 4. Тестування Ітератора (обхід в ширину)
        foreach (var node in body.GetBreadthFirstIterator())
        {
            if (node is LightElementNode el)
                Console.WriteLine($"Знайдено тег: <{el.TagName}>");
            else if (node is LightTextNode txt)
                Console.WriteLine($"Знайдено текст: '{txt.Text}'");
        }

        Console.WriteLine("\n--- Тестування Відвідувача (Visitor) ---");
        // 5. Тестування Відвідувача (екстракція всього тексту)
        var textExtractor = new TextExtractorVisitor();
        body.Accept(textExtractor);
        Console.WriteLine($"Витягнутий текст: {textExtractor.ExtractedText.ToString().Trim()}");
    }
}