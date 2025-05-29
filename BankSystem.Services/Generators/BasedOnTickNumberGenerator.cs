using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public class BasedOnTickUniqueNumberGenerator : IUniqueNumberGenerator
{
    private readonly DateTime _startingPoint;

    public BasedOnTickUniqueNumberGenerator(DateTime startingPoint)
    {
        this._startingPoint = startingPoint;
    }

    public string Generate()
    {
        var elapsedTicks = (DateTime.UtcNow - this._startingPoint).Ticks;

#pragma warning disable CA1305 // Specify IFormatProvider
        return elapsedTicks.ToString().GenerateSha256Hash();
#pragma warning restore CA1305 // Specify IFormatProvider
    }
}
