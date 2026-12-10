# Command Stack Simulator

A small C# console app that simulates a text buffer with undo and redo. Every line you type is appended to the buffer, and `undo` / `redo` step backwards and forwards through those edits. History is tracked with two `Stack<string>` instances, which is the whole point of the exercise.

Built to practice C# fundamentals: classes and methods, `Stack<T>`, string manipulation, `while` loops, and `if` / `else if` chains.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download). `dotnet --version` should print a `10.x` version

## Run it

```bash
git clone https://github.com/Seif-Allah326/Command-Stack.git
cd Command-Stack
dotnet run
```

## How to use it

The app prints a prompt, reads one line, and prints the buffer back. Type text to append it.

| Input | Effect |
| --- | --- |
| Any other text | Appends the text to the end of the buffer and records it as an undo step |
| `undo` | Removes the most recent chunk from the buffer and moves it to the redo stack |
| `redo` | Appends the most recently undone chunk back to the buffer |
| `exit` | Ends the program |

Commands are matched exactly and are case-sensitive.

### Example session

```text
$ dotnet run
Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo):
Hello
Hello
Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo):
, world
Hello, world
Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo):
undo
Hello
Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo):
redo
Hello, world
Type text to append('exit' to exit, 'undo' to undo and 'redo' to redo):
exit
```

## How it works

The app is split in two: Program.cs talks to the user, and TextBuffer.cs holds the state and the logic.

### TextBuffer

TextBuffer owns everything about the text. Three private fields drive it:

- _text, the buffer you are editing.
- _undo, a Stack<string> of the chunks that have been appended, most recent on top.
- _redo, a Stack<string> of the chunks that undo took off, most recent on top.

It exposes four members:

| Member | What it does |
| --- | --- |
| Text | The current buffer, read-only from outside |
| Append(string chunk) | Adds chunk to the end, records it on _undo, and clears _redo |
| bool UndoLast() | Removes the most recent chunk, returns false if there was nothing to undo |
| bool RedoLast() | Puts the most recently undone chunk back, returns false if there was nothing to redo |

Because every chunk was appended at the end, undo removes it by length rather than by searching:

csharp
_text = _text.Substring(0, _text.Length - chunk.Length);


That string surgery lives in a private static helper, Execute, so the undo logic stays readable.

Append clearing _redo is what makes the history behave like a real editor: once you type after undoing, the redo branch is gone.

### Program

Program.cs holds only the input loop. It reads a line, decides which TextBuffer method to call, and prints buffer.Text. It never touches the stacks.

- undo calls buffer.UndoLast()
- redo calls buffer.RedoLast()
- exit breaks the loop
- anything else goes to buffer.Append

The bool return is what lets the loop print "There is nothing to undo!" without checking the stack first.


## Project layout

```text
Command-Stack/
├── Program.cs           # input loop and interface
├── TextBuffer.cs        # undo/redo logic, helper
├── CommandStack.csproj  # project file, targets net10.0
├── .gitignore
└── README.md
```

## Known limitations

- Commands are matched by exact string, so the literal words `undo`, `redo` and `exit` cannot be typed into the buffer.
- One undo step is one whole line. There is no character-level undo and no cursor editing.
- The buffer lives in memory only. Nothing is saved between runs.
- No unit tests yet.


## License

No license yet. Add one (MIT is a common choice for learning projects) if you want other people to reuse the code.

## Author

Seif Hany, [@Seif-Allah326](https://github.com/Seif-Allah326)
