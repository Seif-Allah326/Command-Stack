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

`Program.cs` holds the whole app. Three pieces of state drive it:

- `originalText`, the buffer you are editing.
- `undo`, a `Stack<string>` of the chunks that have been appended, most recent on top.
- `redo`, a `Stack<string>` of the chunks that `undo` took off, most recent on top.

`undo` pops a chunk off `undo`, pushes it onto `redo`, and shortens the buffer by that chunk. `redo` reads the top of `redo`, appends it back onto the buffer, and pushes it onto `undo`. Because every chunk was appended at the end, undo can remove it by length rather than by searching:

```csharp
originalText.Substring(0, originalText.Length - chunk.Length);
```

That helper lives in a nested `Undo` class so the string surgery is separate from the input loop.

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
