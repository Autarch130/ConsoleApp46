using System;
using System.Collections.Generic;
using System.IO;

public interface IMediator
{
    void Notify(object sender, string action, string data = null);
}

public class TextMemento
{
    public string Text { get; private set; }
    public DateTime Timestamp { get; private set; }

    public TextMemento(string text)
    {
        Text = text;
        Timestamp = DateTime.Now;
        SaveToFile();
    }

    private void SaveToFile()
    {
        File.WriteAllText("save.txt", $"{Timestamp}\n{Text}");
    }

    public static TextMemento LoadFromFile()
    {
        if (!File.Exists("save.txt"))
            return null;

        string[] lines = File.ReadAllLines("save.txt");
        if (lines.Length >= 2)
        {
            return new TextMemento(lines[1]);
        }
        return null;
    }
}

public class Canvas
{
    public string Text { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    private IMediator mediator;

    public Canvas(IMediator mediator)
    {
        this.mediator = mediator;
        Text = "";
        X = 100;
        Y = 100;
    }

    public void SetText(string text)
    {
        Text = text;
        mediator.Notify(this, "TextChanged", text);
    }

    public void RestoreFromMemento(TextMemento memento)
    {
        if (memento != null)
        {
            Text = memento.Text;
            Console.WriteLine($"Откат к состоянию: {memento.Timestamp} - Текст: '{Text}'");
        }
    }

    public void Print()
    {
        Console.WriteLine($"Холст: текст '{Text}' на позиции ({X}, {Y})");
    }
}

public class Caretaker
{
    private Stack<TextMemento> history = new Stack<TextMemento>();
    private Canvas canvas;

    public Caretaker(Canvas canvas)
    {
        this.canvas = canvas;
    }

    public void SaveState(string text)
    {
        var memento = new TextMemento(text);
        history.Push(memento);
        Console.WriteLine($"Сохранено состояние: {memento.Timestamp} - Текст: '{text}'");
    }

    public void Undo()
    {
        if (history.Count > 1)
        {
            history.Pop();
            var previousState = history.Peek();
            canvas.RestoreFromMemento(previousState);
        }
        else
        {
            Console.WriteLine("Невозможно отменить: недостаточно истории");
        }
    }
}

public class Toolbar
{
    private IMediator mediator;

    public Toolbar(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public void PrintButton()
    {
        mediator.Notify(this, "Print");
    }

    public void EditTextButton(string newText)
    {
        mediator.Notify(this, "EditText", newText);
    }

    public void UndoButton()
    {
        mediator.Notify(this, "Undo");
    }
}

public class EditorMediator : IMediator
{
    private Canvas canvas;
    private Caretaker caretaker;
    private Toolbar toolbar;

    public EditorMediator()
    {
        canvas = new Canvas(this);
        caretaker = new Caretaker(canvas);
        toolbar = new Toolbar(this);
    }

    public void Notify(object sender, string action, string data = null)
    {
        switch (action)
        {
            case "TextChanged":
                caretaker.SaveState(data);
                break;

            case "Print":
                canvas.Print();
                break;

            case "EditText":
                canvas.SetText(data);
                break;

            case "Undo":
                caretaker.Undo();
                break;
        }
    }

    public Canvas GetCanvas() => canvas;
    public Toolbar GetToolbar() => toolbar;
}

class Program
{
    static void Main()
    {
        EditorMediator mediator = new EditorMediator();
        Toolbar toolbar = mediator.GetToolbar();
        Canvas canvas = mediator.GetCanvas();

        toolbar.EditTextButton("АААААААА");
        toolbar.EditTextButton("ББББББББ");
        toolbar.EditTextButton("ВВВВВВВВ");

        toolbar.PrintButton();

        toolbar.UndoButton();
        toolbar.PrintButton();

        toolbar.UndoButton();
        toolbar.PrintButton();
    }
}