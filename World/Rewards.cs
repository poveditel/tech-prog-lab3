using Lab3.Items;

namespace Lab3.World;

// что получил герой после экспедиции
// Gold < 0 если проиграл, Loot = null если ничего не выпало
public sealed record Rewards(int Experience, int Gold, Item? Loot, int LevelsGained);
