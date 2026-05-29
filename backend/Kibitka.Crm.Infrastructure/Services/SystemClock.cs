using Kibitka.Crm.Application.Abstractions;

namespace Kibitka.Crm.Infrastructure.Services;

public sealed class SystemClock : IClock
{
    public DateTimeOffset GetUtcNow()
    {
        return DateTimeOffset.UtcNow;
    }
}
