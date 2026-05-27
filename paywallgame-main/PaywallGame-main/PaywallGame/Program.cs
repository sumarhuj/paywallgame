using PaywallGame.Enums;
using PaywallGame.Factory;
using PaywallGame.Models;
using PaywallGame.Services;

var players = new List<Player>
{
    new Player
    {
        Name = "Adam",
        Level = 3,
        IsPremium = false,
        HasDlc = false
    },
    new Player
    {
        Name = "Ewa",
        Level = 12,
        IsPremium = true,
        HasDlc = true
    }
};

var gameContents = new List<(string Name, AccessType AccessType, int RequiredLevel)>
{
    ("Startowa lokacja", AccessType.FreeAccess, 1),
    ("Zlota skorka", AccessType.PremiumAccess, 1),
    ("Wieza mistrzow", AccessType.LevelAccess, 10),
    ("Mapa dodatku", AccessType.DlcAccess, 1)
};

foreach (var player in players)
{
    Console.WriteLine($"Gracz: {player.Name}");
    Console.WriteLine($"Poziom: {player.Level}, Premium: {FormatBool(player.IsPremium)}, DLC: {FormatBool(player.HasDlc)}");
    Console.WriteLine();

    foreach (var content in gameContents)
    {
        var strategy = AccessStrategyFactory.Create(content.AccessType, content.RequiredLevel);
        var paywallService = new PaywallService(strategy);

        paywallService.PrintAccessInfo(player, content.Name);
    }

    Console.WriteLine(new string('-', 40));
}

static string FormatBool(bool value)
{
    return value ? "tak" : "nie";
}
