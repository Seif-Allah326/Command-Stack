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
            if (input is null)
            {
                Console.WriteLine("Please, enter a text!");
                continue;
            }
            if (input == "exit") break;
            else if (input == "undo")
            {
                if(!textBuffer.UndoLast()) Console.WriteLine("Nothing to undo!");
            }
            else if (input == "redo")
            {
                if (!textBuffer.RedoLast()) Console.WriteLine("Nothing to redo!");
            }
            else textBuffer.Append(input);
            Console.WriteLine(textBuffer.Text);
        }
    }
    
}