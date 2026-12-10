namespace CommandStack;
class TextBuffer
{
    private  string _text = "";
    private readonly Stack<string> _undo = new();
    private readonly Stack<string> _redo = new();
    public string Text => _text;
    public void Append(string chunk)
    {
        _text = _text + chunk;
        _undo.Push(chunk);
        _redo.Clear();
    }
    public bool UndoLast()
    {
        if (_undo.TryPop(out var chunk))
        {
            _redo.Push(chunk);
            _text = Execute(_text, chunk);
            return true;
        }
        return false;
    }
    public bool RedoLast()
    {
        if (_redo.TryPop(out var chunk))
        {
            _undo.Push(chunk);
            _text += chunk;
            return true;
        }
        return false;
        
    }
    private static string Execute(string _originalText, string chunk)
    {
        if (!_originalText.EndsWith(chunk)) return _originalText;
        _originalText = _originalText.Substring(0, _originalText.Length - chunk.Length);
        return _originalText;
    }
}