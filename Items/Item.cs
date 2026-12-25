namespace Lab3.Items;

public abstract class Item
{
    private readonly List<Enchantment> enchantments;

    protected Item(string code, string name, int basePrice)
    {
        Code = code;
        Name = name;
        BasePrice = basePrice;
        enchantments = new List<Enchantment>();
    }

    // конструктор копирования для Copy() в наследниках
    protected Item(Item source)
    {
        Code = source.Code;
        Name = source.Name;
        BasePrice = source.BasePrice;
        // новый список, иначе зачарования будут общие у копии и оригинала
        enchantments = new List<Enchantment>(source.enchantments);
    }

    // код шаблона
    public string Code { get; }

    public string Name { get; }

    private int BasePrice { get; }

    public int Price => BasePrice + enchantments.Sum(enchantment => enchantment.BonusPrice);

    public IReadOnlyList<Enchantment> Enchantments => enchantments.AsReadOnly();

    // подходящие зачарования
    public abstract IReadOnlyList<Enchantment> PossibleEnchantments { get; }

    // статы текстом, типа "урон 12"
    public abstract string Description { get; }

    // Prototype - копирует каждый наследник сам
    public abstract Item Copy();

    public void Enchant(Enchantment enchantment)
    {
        if (!PossibleEnchantments.Contains(enchantment))
        {
            throw new ArgumentException($"Зачарование '{enchantment.Name}' не подходит для предмета '{Name}'");
        }

        enchantments.Add(enchantment);
    }
}
