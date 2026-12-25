using Lab3.Combat;

namespace Lab3.World;

// отчет по экспедиции (сид, локация, бой, награда)
public sealed record ExpeditionReport(int Seed, string LocationCode, BattleReport Battle, Rewards Rewards);
