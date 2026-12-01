# Впровадження поведінкових шаблонів проєктування

1. Memento (GameMemento, GameHistoryCaretaker) - збереження та відновлення знімків стану гри (Undo).
2. Observer (IGameObserver, GameEventPublisher, BattleLogObserver) - підписка та сповіщення про ігрові події.
3. State (ICharacterState, NormalCharacterState, DefendingCharacterState, DefeatedCharacterState) - розрахунок шкоди залежно від стану персонажа.
4. Visitor (ITextNodeVisitor, DocumentStatisticsVisitor) - обхід деревовидної структури документа та підрахунок елементів.
