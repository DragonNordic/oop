using System;
using System.Collections.Generic;

class DocumentSnapshot
{
    public DocumentSnapshot(string text, int cursorPosition)
    {
        Text = text;
        CursorPosition = cursorPosition;
    }

    public string Text { get; }
    public int CursorPosition { get; }
}

class TextEditor
{
    public string Text { get; private set; } = string.Empty;
    public int CursorPosition { get; private set; }

    public void Type(string value)
    {
        Text += value;
        CursorPosition = Text.Length;
    }

    public void MoveCursor(int position)
    {
        if (position < 0 || position > Text.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        CursorPosition = position;
    }

    public DocumentSnapshot Save()
    {
        return new DocumentSnapshot(Text, CursorPosition);
    }

    public void Restore(DocumentSnapshot snapshot)
    {
        Text = snapshot.Text;
        CursorPosition = snapshot.CursorPosition;
    }

    public void PrintState(string label)
    {
        Console.WriteLine($"{label}: \"{Text}\" (cursor: {CursorPosition})");
    }
}

class History
{
    private readonly Stack<DocumentSnapshot> _snapshots = new Stack<DocumentSnapshot>();

    public void Push(DocumentSnapshot snapshot)
    {
        _snapshots.Push(snapshot);
    }

    public DocumentSnapshot Pop()
    {
        if (_snapshots.Count == 0)
        {
            throw new InvalidOperationException("History is empty.");
        }

        return _snapshots.Pop();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 7: Memento");

        var editor = new TextEditor();
        var history = new History();

        editor.Type("Hello");
        history.Push(editor.Save());
        editor.PrintState("State 1");

        editor.Type(", world");
        history.Push(editor.Save());
        editor.PrintState("State 2");

        editor.Type("!");
        editor.PrintState("State 3");

        editor.Restore(history.Pop());
        editor.PrintState("After undo #1");

        editor.Restore(history.Pop());
        editor.PrintState("After undo #2");
    }
}
