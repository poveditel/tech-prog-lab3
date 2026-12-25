namespace Lab3.Combat;

// итог боя: участники, исход и лог событий
public sealed record BattleReport(Participant Hero, Participant Enemy, Outcome Outcome, IReadOnlyList<BattleEvent> Events);
