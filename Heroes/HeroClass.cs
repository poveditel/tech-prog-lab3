using Lab3.Core;
using Lab3.Items;
using Lab3.Kits;

namespace Lab3.Heroes;

// enum в шарпе не умеет хранить данные, поэтому сделал так:
// готовые статические объекты + private конструктор
public sealed class HeroClass
{
    // лямбда которая делает фабрику снаряжения
    public static readonly HeroClass Warrior = new("warrior", "Воин", 120, catalog => new WarriorKitFactory(catalog));
    public static readonly HeroClass Ranger = new("ranger", "Следопыт", 100, catalog => new RangerKitFactory(catalog));
    public static readonly HeroClass Mage = new("mage", "Маг", 85, catalog => new MageKitFactory(catalog));

    // все классы
    public static readonly IReadOnlyList<HeroClass> Values = [Warrior, Ranger, Mage];

    private readonly Func<ItemCatalog, IStarterKitFactory> starterKit;

    private HeroClass(string code, string displayName, int baseHealth, Func<ItemCatalog, IStarterKitFactory> starterKit)
    {
        Code = code;
        DisplayName = displayName;
        BaseHealth = baseHealth;
        this.starterKit = starterKit;
    }

    public string Code { get; }

    public string DisplayName { get; }

    public int BaseHealth { get; }

    public static HeroClass ByCode(string code)
    {
        return Values.FirstOrDefault(heroClass => heroClass.Code == code)
            ?? throw new UnknownCodeException("Класс героя", code);
    }

    // у каждого класса своя фабрика
    public IStarterKitFactory GetStarterKit(ItemCatalog catalog)
    {
        return starterKit(catalog);
    }
}
