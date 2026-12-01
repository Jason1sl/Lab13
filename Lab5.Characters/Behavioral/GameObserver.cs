namespace Lab5.Characters.Behavioral;
public interface IGameObserver { void OnGameEvent(string t, string m); }
public class GameEventPublisher { private readonly List<IGameObserver> _o = new(); public void Subscribe(IGameObserver o) { if (!_o.Contains(o)) _o.Add(o); } public void Notify(string t, string m) { foreach (var o in _o) o.OnGameEvent(t, m); } }
public class BattleLogObserver : IGameObserver { private readonly List<string> _l = new(); public IReadOnlyList<string> Logs { get { return _l.AsReadOnly(); } } public void OnGameEvent(string t, string m) { _l.Add($"[{t}] {m}"); } }
