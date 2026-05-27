using PaywallGame.Models;

namespace PaywallGame.Strategies;

public class PremiumAccessStrategy : IAccessStrategy
{
    public bool CanAccess(Player player)
    {
        return player.IsPremium;
    }

    public string GetInfo()
    {
        return "Wymagane konto premium.";
    }
}
