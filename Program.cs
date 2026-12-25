using System.Text;
using Lab3;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// запуск: просто так - игра, с demo - показ паттернов
if (args.Length > 0 && args[0] == "demo")
{
    Demo.Run();
}
else
{
    Game.Run();
}
