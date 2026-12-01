using Lab5.Characters.Data;
namespace Lab5.Characters.Behavioral;
public sealed class GameMemento { public DateTime CreatedAt { get; } public string Label { get; } internal GameStateData StateSnapshot { get; } internal GameMemento(GameStateData s, string l) { StateSnapshot = s; Label = l; CreatedAt = DateTime.UtcNow; } }
public class GameHistoryCaretaker { private readonly Stack<GameMemento> _h = new(); public int Count { get { return _h.Count; } } public void SaveBackup(Game g, string l = "Auto") { _h.Push(new GameMemento(g.ExportState(), l)); } public bool Undo(Game g) { if (_h.Count == 0) return false; g.ImportState(_h.Pop().StateSnapshot); return true; } }
