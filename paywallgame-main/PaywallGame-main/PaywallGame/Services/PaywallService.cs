using PaywallGame.Models;
using PaywallGame.Strategies;

namespace PaywallGame.Services;

public class PaywallService
{
    private readonly IAccessStrategy _accessStrategy;

    public PaywallService(IAccessStrategy accessStrategy)
    {
        _accessStrategy = accessStrategy;
    }

    public bool HasAccess(Player player)
    {
        return _accessStrategy.CanAccess(player);
    }

    public void PrintAccessInfo(Player player, string contentName)
    {
        var result = HasAccess(player) ? "MA DOSTEP" : "NIE MA DOSTEPU";

        Console.WriteLine($"{contentName}: {result}");
        Console.WriteLine($"Warunek: {_accessStrategy.GetInfo()}");
        Console.WriteLine();
    }
}
