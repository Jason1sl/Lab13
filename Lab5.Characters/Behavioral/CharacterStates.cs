namespace Lab5.Characters.Behavioral;
public interface ICharacterState { string StateName { get; } bool CanAct { get; } int CalculateIncomingDamage(int d, int a); }
public class NormalCharacterState : ICharacterState { public string StateName { get { return "Normal"; } } public bool CanAct { get { return true; } } public int CalculateIncomingDamage(int d, int a) { return Math.Max(1, d - a); } }
public class DefendingCharacterState : ICharacterState { public string StateName { get { return "Defending"; } } public bool CanAct { get { return true; } } public int CalculateIncomingDamage(int d, int a) { return Math.Max(1, Math.Max(1, d - a) / 2); } }
public class DefeatedCharacterState : ICharacterState { public string StateName { get { return "Defeated"; } } public bool CanAct { get { return false; } } public int CalculateIncomingDamage(int d, int a) { return 0; } }
