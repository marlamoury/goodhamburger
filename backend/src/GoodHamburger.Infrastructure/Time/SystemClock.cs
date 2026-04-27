using GoodHamburger.Application.Abstractions;

namespace GoodHamburger.Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

