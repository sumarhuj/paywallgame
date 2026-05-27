using PaywallGame.Enums;
using PaywallGame.Strategies;

namespace PaywallGame.Factory;

public static class AccessStrategyFactory
{
    public static IAccessStrategy Create(AccessType accessType, int requiredLevel = 1)
    {
        return accessType switch
        {
            AccessType.FreeAccess => new FreeAccessStrategy(),
            AccessType.PremiumAccess => new PremiumAccessStrategy(),
            AccessType.LevelAccess => new LevelAccessStrategy(requiredLevel),
            AccessType.DlcAccess => new DlcAccessStrategy(),
            _ => throw new ArgumentOutOfRangeException(nameof(accessType), accessType, "Nieznany typ dostepu.")
        };
    }
}
