namespace Lab5.Text.Patterns;

public sealed class DocumentSession
{
    private static readonly object _lock = new();
    private static DocumentSession? _instance;

    public TextFactory ActiveDocument { get; private set; }

    private DocumentSession(string initialTitle)
    {
        ActiveDocument = new TextFactory(initialTitle);
    }

    public static DocumentSession Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new DocumentSession("Untitled Document");
                }
            }
            return _instance;
        }
    }

    public TextFactory ResetDocument(string title)
    {
        ActiveDocument = new TextFactory(title);
        return ActiveDocument;
    }
}
