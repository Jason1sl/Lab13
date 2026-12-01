using Lab5.Characters;
using Lab5.Characters.Behavioral;
using Lab5.Characters.Interfaces;
using Lab5.Text;
using Lab5.Text.Behavioral;
using Moq;
using Xunit;
namespace Lab5.Tests;
public class BehavioralPatternsTests { [Fact] public void Memento_RestoresState() { var d = new Mock<IDisplayer>(); var g = new Game(d.Object); var h = new GameHistoryCaretaker(); var a = g.CreateCharacter("A", 100, 5, 20); var b = g.CreateCharacter("B", 80, 2, 10); h.SaveBackup(g); g.PerformAttack(a, b); Assert.True(h.Undo(g)); Assert.Equal(80, g.FindCharacter("B")!.CurrentHealth); } [Fact] public void Observer_Notifies() { var p = new GameEventPublisher(); var l = new BattleLogObserver(); p.Subscribe(l); p.Notify("ATK", "Hit"); Assert.Single(l.Logs); } [Fact] public void State_CalculatesDamage() { Assert.Equal(15, new NormalCharacterState().CalculateIncomingDamage(20, 5)); Assert.Equal(7, new DefendingCharacterState().CalculateIncomingDamage(20, 5)); Assert.Equal(0, new DefeatedCharacterState().CalculateIncomingDamage(20, 5)); } [Fact] public void Visitor_CountsNodes() { var doc = new TextFactory("R"); doc.AddHeading("H", 0); doc.AddParagraph("P"); var vis = new DocumentStatisticsVisitor(); vis.Traverse(doc.Root); Assert.Equal(2, vis.ContainersCount); Assert.Equal(1, vis.ParagraphsCount); } }
