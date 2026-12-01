using Lab5.Text.Data;

namespace Lab5.Text.Interfaces;

public interface ITextRepository
{
    void Save(TextDocumentData data, string filePath);
    TextDocumentData? Load(string filePath);
}
