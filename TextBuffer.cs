namespace CommandStack;
class TextBuffer
{
    private  string _text = "";
    private readonly Stack<string> _undo = new();
    private readonly Stack<string> _redo = new();
    public string Text => _text;
    public void Append(string chunck)
    {
        _text = _text + chunck;
        _undo.Push(chunck);
        _redo.Clear();
    }
    public bool UndoLast()
    {
        if (_undo.TryPop(out var chunck))
        {
            _redo.Push(chunck);
            _text = Execute(_text, chunck);
            return true;
        }
        return false;
    }
    public bool RedoLast()
    {
        if (_redo.TryPop(out var chunck))
        {
            _undo.Push(chunck);
            _text += chunck;
            return true;
        }
        return false;
        
    }
    private static string Execute(string _originalText, string _textToAppend)
    {
        if (!_originalText.EndsWith(_textToAppend)) return _originalText;
        _originalText = _originalText.Substring(0, _originalText.Length - _textToAppend.Length);
        return _originalText;
    }
}