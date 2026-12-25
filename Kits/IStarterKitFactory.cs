using Lab3.Items;

namespace Lab3.Kits;

// Абстрактная фабрика для стартового шмота
public interface IStarterKitFactory
{
    // оружие
    Weapon CreateWeapon();

    // броня
    Armor CreateArmor();
}
