namespace Lab5.Text.Data;

public record TextNodeData(
    string Id,
    string NodeType,
    string Name,
    string? Content,
    string? Extra,
    int Rank,
    List<TextNodeData> Children);

public record TextDocumentData(
    string Title,
    TextNodeData RootNode);
