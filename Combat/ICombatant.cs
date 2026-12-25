namespace Lab3.Combat;

// общий интерфейс для героя и врагов
public interface ICombatant
{
    // код (класс героя или тип врага)
    string Code { get; }

    string Name { get; }

    int Health { get; }

    int MaxHealth { get; }

    bool IsAlive { get; }

    // делает удар
    Hit RollDamage();

    // принимает удар, возвращает сколько урона реально прошло
    int ReceiveHit(int damage);
}
