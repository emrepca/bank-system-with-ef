using BankSystem.Services.Helpers;

namespace BankSystem.Services.Generators;

public sealed class SimpleGenerator : IUniqueNumberGenerator
{
    private static SimpleGenerator _instance;
    private static readonly object _lock = new object();
    private long _lastNumber = 1234567890;

    private SimpleGenerator()
    {
    }

#pragma warning disable CA1508
    public static SimpleGenerator Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new SimpleGenerator();
                    }
                }
            }
            return _instance;
        }
    }
#pragma warning restore CA1508

    public string Generate()
    {
        lock (_lock)
        {
            this._lastNumber++;
#pragma warning disable CA1305 // Specify IFormatProvider
            return this._lastNumber.ToString().GenerateMd5Hash();
#pragma warning restore CA1305 // Specify IFormatProvider
        }
    }
}
