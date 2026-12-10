using System;
namespace CommandStack;
class Program
{
    static void Main(string[] args)
    {
        var textBuffer = new TextBuffer();
        while (true)
        {
            
            Console.WriteLine("Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo): ");
            var input = Console.ReadLine();
            if (input is null) break;
            if (input == "exit") break;
            else if (input == "undo")
            {
                if(!textBuffer.UndoLast()) Console.WriteLine("Nothing to undo!");
            }
            else if (input == "redo")
            {
                if (!textBuffer.RedoLast()) Console.WriteLine("Nothing to redo!");
            }
            else if (input.Length > 0) textBuffer.Append(input);
            Console.WriteLine(textBuffer.Text);
        }
    }
    
}