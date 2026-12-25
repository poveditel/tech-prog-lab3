namespace Lab3.Core;

// Singleton - один рандом на всю игру
public sealed class Dice
{
    // сам экземпляр
    private static Dice? instance;

    private Random random = new();

    // private чтобы нельзя было сделать new Dice()
    private Dice()
    {
    }

    // создается при первом обращении (??=)
    public static Dice Instance => instance ??= new Dice();

    // с одинаковым сидом броски будут одинаковые
    public void Reseed(int seed)
    {
        random = new Random(seed);
    }

    // рандомный сид
    public int NextSeed()
    {
        return random.Next(1_000_000);
    }

    // число от min до max (включительно)
    public int Roll(int min, int max)
    {
        return random.Next(min, max + 1);
    }

    // true с шансом probability (0..1)
    public bool Chance(double probability)
    {
        return random.NextDouble() < probability;
    }

    // рандомный элемент из списка
    public T Pick<T>(IReadOnlyList<T> options)
    {
        return options[random.Next(options.Count)];
    }
}
